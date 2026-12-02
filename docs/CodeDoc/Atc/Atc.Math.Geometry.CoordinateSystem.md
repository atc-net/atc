<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Math.Geometry.CoordinateSystem

<br />

## CartesianHelper
CoordinateSystemHelper

>```csharp
>public static class CartesianHelper
>```

### Static Methods

#### ComputeCoordinateFromPolar
>```csharp
>Point2D ComputeCoordinateFromPolar(double angle, double radius)
>```
><b>Summary:</b> Computes the coordinate from polar coordinates using a clock-face convention: the angle is shifted by -90 degrees, so 0 degrees gives (0, -radius), which is "up" on a screen where y points down, and the angle increases clockwise on such a screen.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angle`&nbsp;&nbsp;-&nbsp;&nbsp;The angle, in degrees, in the clock-face convention described above.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius.<br />
>
><b>Returns:</b> The point at `radius` from the origin.
>
><b>Remarks:</b> For the mathematical convention (0 degrees along +x, increasing counter-clockwise), use `Atc.Math.Geometry.CoordinateSystem.CartesianHelper.DirectionFromDegrees(System.Double)` or `Atc.Math.Geometry.CoordinateSystem.CartesianHelper.PointFromHeading(Atc.Point2D,System.Double,System.Double)`.
#### DirectionFromDegrees
>```csharp
>Point2D DirectionFromDegrees(double degrees)
>```
><b>Summary:</b> Returns the unit vector for a heading, using the mathematical convention (0 degrees along +x, increasing counter-clockwise): (cos, sin).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading, in degrees.<br />
>
><b>Returns:</b> A vector of length 1 pointing along the heading.
#### DistanceBetweenTwoPoints
>```csharp
>double DistanceBetweenTwoPoints(Point2D pointA, Point2D pointB)
>```
><b>Summary:</b> The Euclidean distance between two points of the plane with Cartesian coordinates (x1,y1) and (x2,y2). d = Sqrt((x2-x1)^2 + (y2-y1)^2)
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pointA`&nbsp;&nbsp;-&nbsp;&nbsp;The first point2d<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pointB`&nbsp;&nbsp;-&nbsp;&nbsp;The second point2d<br />
>
><b>Returns:</b> The distance
#### DistanceBetweenTwoPoints
>```csharp
>double DistanceBetweenTwoPoints(Point3D pointA, Point3D pointB)
>```
><b>Summary:</b> This is the Cartesian version of Pythagoras' theorem. In three-dimensional space, the distance between points (x1,y1,z1) and (x2,y2,z2). d = Sqrt((x2-x1)^2 + (y2-y1)^2 + (z2-z1)^2)
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pointA`&nbsp;&nbsp;-&nbsp;&nbsp;The first point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`pointB`&nbsp;&nbsp;-&nbsp;&nbsp;The second point<br />
>
><b>Returns:</b> The distance
#### DistanceBetweenTwoPoints
>```csharp
>double DistanceBetweenTwoPoints(CartesianCoordinate coordinateA, CartesianCoordinate coordinateB)
>```
><b>Summary:</b> Calculate the distance between two points.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`coordinateA`&nbsp;&nbsp;-&nbsp;&nbsp;The coordinate a.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`coordinateB`&nbsp;&nbsp;-&nbsp;&nbsp;The coordinate b.<br />
>
><b>Returns:</b> Returns the distance between two points.
#### DistanceBetweenTwoPoints
>```csharp
>double DistanceBetweenTwoPoints(double x1, double y1, double x2, double y2)
>```
><b>Summary:</b> The Euclidean distance between two points of the plane with Cartesian coordinates (x1,y1) and (x2,y2). d = Sqrt((x2-x1)^2 + (y2-y1)^2)
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`x1`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the x-axis of the first point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`y1`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the y-axis of the first point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`x2`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the x-axis of the second point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`y2`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the y-axis of the second point<br />
>
><b>Returns:</b> Returns the distance between two points.
#### DistanceBetweenTwoPoints
>```csharp
>double DistanceBetweenTwoPoints(double x1, double y1, double z1, double x2, double y2, double z2)
>```
><b>Summary:</b> This is the Cartesian version of Pythagoras' theorem. In three-dimensional space, the distance between points (x1,y1,z1) and (x2,y2,z2). d = Sqrt((x2-x1)^2 + (y2-y1)^2 + (z2-z1)^2)
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`x1`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the x-axis of the first point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`y1`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the y-axis of the first point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`z1`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the z-axis of the first point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`x2`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the x-axis of the second point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`y2`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the y-axis of the second point<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`z2`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the z-axis of the second point<br />
>
><b>Returns:</b> Returns the distance between two points.
#### HeadingDegrees
>```csharp
>double HeadingDegrees(Point2D from, Point2D to)
>```
><b>Summary:</b> Returns the heading from one point to another in degrees, using the mathematical convention (0 degrees along +x, increasing counter-clockwise).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`from`&nbsp;&nbsp;-&nbsp;&nbsp;The start point.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`to`&nbsp;&nbsp;-&nbsp;&nbsp;The point to look at.<br />
>
><b>Returns:</b> The heading in the range [0, 360); 0 when the points are equal.
#### MirrorHeading
>```csharp
>double MirrorHeading(double headingDegrees, double axisDegrees)
>```
><b>Summary:</b> Mirrors a heading across an axis direction, for example to get the left-hand version of a right-hand shape.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading to mirror, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`axisDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The direction of the mirror axis, in degrees (0 mirrors across the x axis, 90 across the y axis).<br />
>
><b>Returns:</b> The mirrored heading in the range [0, 360).
#### PointFromHeading
>```csharp
>Point2D PointFromHeading(Point2D start, double headingDegrees, double distance)
>```
><b>Summary:</b> Returns the point reached by moving a distance from a start point along a heading (mathematical convention: 0 degrees along +x, increasing counter-clockwise).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start point.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading to move along, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`distance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to move; a negative distance moves backwards.<br />
>
><b>Returns:</b> The end point.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
