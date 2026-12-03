namespace WebRPG.Api.Models;

public class Platform
{
    private readonly int _xPosition;
    private readonly int _yPosition;
    private readonly int _width;
    private readonly int _height;

    public Platform(int xPosition, int yPosition, int width, int height)
    {
        _xPosition = xPosition;
        _yPosition = yPosition;
        _width = width;
        _height = height;
    }

    public int XPosition => _xPosition;
    public int YPosition => _yPosition;
    public int Width => _width;
    public int Height => _height;

    public object GetPlatformInformation() => new
    {
        xPosition = _xPosition,
        yPosition = _yPosition,
        width = _width,
        height = _height
    };
}

