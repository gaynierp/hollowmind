namespace WebRPG.Api.Models;

// TODO: This class stores level geometry; JavaScript performs frame-by-frame collision.
public class Platform
{
    private readonly int _xPosition;
    private readonly int _yPosition;
    private readonly int _width;
    private readonly int _height;

    public Platform(int xPosition, int yPosition, int width, int height)
    {
        // TODO: Validate that positions are non-negative and dimensions are positive.
        _xPosition = xPosition;
        _yPosition = yPosition;
        _width = width;
        _height = height;
    }

    // TODO: Return a DTO or record if the JSON contract grows.
    public object GetPlatformInformation() => new
    {
        xPosition = _xPosition,
        yPosition = _yPosition,
        width = _width,
        height = _height
    };
}

