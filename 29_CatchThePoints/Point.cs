using System;
using System.Collections.Generic;
using System.Text;


namespace _29_CatchThePoints;

internal class Point : Panel
{
    readonly static Random random = new Random();
    public const int PointSize = 15;
    Size formSize = new Size(Form1.FormSize, Form1.FormSize);
    

    public Startposition Start { get; private set; }

    public Point()
    {
        Left = random.Next(formSize.Width - PointSize);
        Top = random.Next(formSize.Height - PointSize);
        Start = SetStartPosition(formSize);
    }
    private Startposition SetStartPosition(Size formSize)
    {
        Startposition position = Startposition.TopLeft;

        if (Left >= formSize.Width / 2 && Top <= formSize.Height / 2)
            position = Startposition.TopRight;
        else if (Left <= formSize.Width / 2 && Top >= formSize.Height / 2)
            position = Startposition.BottomLeft;
        else if (Left >= formSize.Width / 2 && Top >= formSize.Height / 2)
            position = Startposition.BottomRight;

        return position;
    }
}
