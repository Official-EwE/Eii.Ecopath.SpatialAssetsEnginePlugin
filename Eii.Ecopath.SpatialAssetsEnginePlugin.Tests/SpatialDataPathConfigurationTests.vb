Imports System.IO
Imports System.Reflection
Imports System.Xml
Imports Eii.Ecopath.SpatialAssetsEnginePlugin.SpatialData
Imports EwECore.Common
Imports FluentAssertions
Imports Xunit

Public Class SpatialDataPathConfigurationTests
    <Theory>
    <InlineData("ssp126\mean\phyc_surface-150m_annual", "phyc_2000.asc")>
    <InlineData("ssp126/mean/phyc_surface-150m_annual", "phyc_2000.asc")>
    <InlineData("ssp126\mean\phyc_surface-150m_annual", "nested\phyc_2000.asc")>
    Public Sub MultiFileDataset_ResolvesRelativeWindowsSeparators(source As String, fileName As String)
        ' Arrange
        Dim root = Path.Combine(Path.GetTempPath(), "spatial-dataset-config")
        Dim document As New XmlDocument()
        document.LoadXml($"<Configuration><Name>Primary Production</Name><Variable>LayerBiomassRelativeForcing</Variable><Source IsRelative=""True"">{source}</Source><Seasonal EndDate=""2100-01-01"">False</Seasonal><Files><File Date=""2000-01-01"">{fileName}</File></Files></Configuration>")
        Dim dataset As New cASCIIFilesDataSetPlugin()
        Dim configuration = document.DocumentElement

        ' Act
        dataset.Configuration(document, root) = configuration

        ' Assert
        Dim expectedSource = Path.Combine(root, source.Replace("\"c, Path.DirectorySeparatorChar))
        Dim expectedFile = Path.Combine(expectedSource, fileName.Replace("\"c, Path.DirectorySeparatorChar))
        dataset.Source.Should().Be(expectedSource)
        ReadFilePath(dataset, New Date(2000, 1, 1)).Should().Be(expectedFile)
    End Sub

    <Theory>
    <InlineData("ssp126\mean\phyc_2000.asc")>
    <InlineData("ssp126/mean/phyc_2000.asc")>
    Public Sub SingleFileDataset_ResolvesRelativeSeparators(relativeSource As String)
        ' Arrange
        Dim root = Path.Combine(Path.GetTempPath(), "single-file-dataset-config")
        Dim document As New XmlDocument()
        document.LoadXml($"<Configuration><Name>Primary Production</Name><Variable>LayerBiomassRelativeForcing</Variable><File Date=""2000-01-01"" IsRelative=""True"">{relativeSource}</File></Configuration>")
        Dim dataset As New cSingleFileDataSetPlugin()

        ' Act
        dataset.Configuration(document, root) = document.DocumentElement

        ' Assert
        Dim expectedSource = Path.Combine(root, relativeSource.Replace("\"c, Path.DirectorySeparatorChar))
        dataset.Source.Should().Be(expectedSource)
    End Sub

    <Fact>
    Public Sub MultiFileDataset_PreservesWindowsAbsoluteSource()
        ' Arrange
        Dim source = "C:\climate\rasters"
        Dim document As New XmlDocument()
        document.LoadXml($"<Configuration><Name>Primary Production</Name><Variable>LayerBiomassRelativeForcing</Variable><Source IsRelative=""False"">{source}</Source><Seasonal EndDate=""2100-01-01"">False</Seasonal><Files><File Date=""2000-01-01"">phyc_2000.asc</File></Files></Configuration>")
        Dim dataset As New cASCIIFilesDataSetPlugin()

        ' Act
        dataset.Configuration(document, Path.GetTempPath()) = document.DocumentElement

        ' Assert
        dataset.Source.Should().Be(source)
    End Sub

    Private Shared Function ReadFilePath(dataset As cASCIIFilesDataSetPlugin, [date] As Date) As String
        Dim fileProperty = dataset.GetType().GetProperty("File", BindingFlags.Instance Or BindingFlags.Public)
        Return DirectCast(fileProperty.GetValue(dataset, New Object() {[date]}), String)
    End Function
End Class
