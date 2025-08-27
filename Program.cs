/* Create a class named “Point” and 2 properties: X-coordinate and Y-coordinate. Instantiate 2 points:
   P1 and P2. Create a method to determine if P2 is to the right or left of P1 or on same axis ,
   by comparing the x xoordinates. ( if p1.x is more than p2.x , it is to the right ) */

static void CompareLocation()
{
   Point p1 = new Point();
   Point p2 = new Point();

   p1.XCoordinate = 3.0;
   p2.XCoordinate = 3.0;

   if (p1.XCoordinate > p2.XCoordinate)
   {
       Console.WriteLine("Point 2 is to the left of Point 1");
   }
   else if (p1.XCoordinate < p2.XCoordinate)
   { 
       Console.WriteLine("Point 2 is to the right of Point 1");
   }
   else
   {
       Console.WriteLine("Point 1 and Point 2 are vertically aligned");
   }
}

CompareLocation();

class Point
{
    public double XCoordinate { get; set; }
    public double YCoordinate { get; set; }
}

