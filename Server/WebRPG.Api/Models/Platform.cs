namespace WebRPG.Api.Models;

// STEPS TO FINISH THIS CLASS:
// 1. Keep the four private fields because they describe the platform rectangle.
// 2. In JavaScript, read these values and draw a rectangle with canvas.fillRect(...).
// 3. In JavaScript, compare the player rectangle with this rectangle every animation frame.
// 4. Do not move collision calculations into C#; C# only sends the level data.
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

    // STEPS TO IMPROVE THE API DATA LATER:
    // 1. Create a PlatformData record with xPosition, yPosition, width, and height.
    // 2. Return that record instead of an anonymous object.
    // 3. In JavaScript, read the matching JSON property names.
    public object GetPlatformInformation() => new
    {
        xPosition = _xPosition,
        yPosition = _yPosition,
        width = _width,
        height = _height
    };
}

