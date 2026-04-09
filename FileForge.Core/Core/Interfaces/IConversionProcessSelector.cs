namespace FileForge.Core.Core.Interfaces;

public interface IConversionProcessSelector
{
    IConversionProcess? Select(string sourceFormat, string targetFormat);
}
