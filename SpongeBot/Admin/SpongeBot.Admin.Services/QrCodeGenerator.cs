using NgSoftware.SpongeBot.Admin.Services.Contracts;
using QRCoder;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IQrCodeGenerator"/>
public class QrCodeGenerator : IQrCodeGenerator, IAdminServicesAnchor
{
    string IQrCodeGenerator.GenerateQrSvg(string val)
    {
        var generator = new QRCodeGenerator();
        var qrData = generator.CreateQrCode(val, QRCodeGenerator.ECCLevel.Default);
        var code = new SvgQRCode(qrData);
        var pixelSize = 10;

        return code.GetGraphic(pixelSize, "#000", "none");
    }
}
