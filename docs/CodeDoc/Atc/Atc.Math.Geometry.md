<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Math.Geometry

<br />

## Arc2D
Represents a circular arc in 2-D space. Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise).

>```csharp
>public struct Arc2D : IEquatable<Arc2D>
>```

### Static Methods

#### FromStartHeading
>```csharp
>Arc2D FromStartHeading(Point2D start, double headingDegrees, double radius, double sweepDegrees, bool turnLeft)
>```
><b>Summary:</b> Creates the arc that starts at a point with a heading and turns left or right, which is how a path is usually built piece by piece.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start point of the arc.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The direction of travel at the start point, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the arc; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sweepDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The central angle to follow, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; to turn left (counter-clockwise);  to turn right.<br />
>
><b>Returns:</b> The arc, with a positive `Atc.Math.Geometry.Arc2D.SweepDegrees` when turning left and a negative one when turning right.
### Properties

#### Bounds
>```csharp
>Bounds
>```
><b>Summary:</b> Gets the smallest axis-aligned box that contains the arc (not the whole circle).
#### Center
>```csharp
>Center
>```
><b>Summary:</b> The center of the circle.
#### EndHeadingDegrees
>```csharp
>EndHeadingDegrees
>```
><b>Summary:</b> Gets the direction of travel at `Atc.Math.Geometry.Arc2D.EndPoint`, in degrees in the range [0, 360).
#### EndPoint
>```csharp
>EndPoint
>```
><b>Summary:</b> Gets the last point of the arc.
#### Length
>```csharp
>Length
>```
><b>Summary:</b> Gets the length of the arc.
#### Radius
>```csharp
>Radius
>```
><b>Summary:</b> The radius of the circle; expected to be greater than 0.
#### StartDegrees
>```csharp
>StartDegrees
>```
><b>Summary:</b> The angle, seen from `Center`, at which the arc starts.
#### StartHeadingDegrees
>```csharp
>StartHeadingDegrees
>```
><b>Summary:</b> Gets the direction of travel at `Atc.Math.Geometry.Arc2D.StartPoint`, in degrees in the range [0, 360).
#### StartPoint
>```csharp
>StartPoint
>```
><b>Summary:</b> Gets the first point of the arc.
#### SweepDegrees
>```csharp
>SweepDegrees
>```
><b>Summary:</b> The signed central angle of the arc: positive runs counter-clockwise (turns left), negative runs clockwise (turns right).
### Methods

#### ClosestPoint
>```csharp
>Point2D ClosestPoint(Point2D point)
>```
><b>Summary:</b> Returns the point on the arc that is closest to the specified point.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to project onto the arc.<br />
>
><b>Returns:</b> The closest point on the arc; `Atc.Math.Geometry.Arc2D.StartPoint` when `point` is the center.
#### ContainsAngle
>```csharp
>bool ContainsAngle(double degrees)
>```
><b>Summary:</b> Determines whether a direction, seen from `Atc.Math.Geometry.Arc2D.Center`, falls within the arc's sweep.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;The angle to test, in degrees; any value, it is wrapped first.<br />
>
><b>Returns:</b> <see langword="true" /> if the angle lies on the arc, ends included; otherwise, <see langword="false" />.
#### Deconstruct
>```csharp
>void Deconstruct(out Point2D Center, out double Radius, out double StartDegrees, out double SweepDegrees)
>```
#### DistanceTo
>```csharp
>double DistanceTo(Point2D point)
>```
><b>Summary:</b> Returns the shortest distance from the specified point to the arc.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to measure from.<br />
>
><b>Returns:</b> The distance to the closest point on the arc.
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(Arc2D other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### PointAt
>```csharp
>Point2D PointAt(double fraction)
>```
><b>Summary:</b> Returns the point at a fraction of the way along the arc.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fraction`&nbsp;&nbsp;-&nbsp;&nbsp;0 returns , 1 returns .<br />
>
><b>Returns:</b> The point on the arc.
#### Reverse
>```csharp
>Arc2D Reverse()
>```
><b>Summary:</b> Returns the same arc running the other way.
>
><b>Returns:</b> An arc that starts at `Atc.Math.Geometry.Arc2D.EndPoint` and ends at `Atc.Math.Geometry.Arc2D.StartPoint`.
#### ToString
>```csharp
>string ToString()
>```

<br />

## BoundingBox2D
Represents an axis-aligned rectangle in 2-D space, for example the extent of a drawing, a zoom-to-fit area or a selection box.
><b>Remarks:</b> Use `Atc.Math.Geometry.BoundingBox2D.Empty` as the starting point when collecting points: `default(BoundingBox2D)` is the single point (0, 0), not an empty box.

>```csharp
>public struct BoundingBox2D : IEquatable<BoundingBox2D>
>```

### Static Properties

#### Empty
>```csharp
>Empty
>```
><b>Summary:</b> Gets a box that contains nothing. Including a point or taking the union with another box returns that point or box.
### Static Methods

#### Of
>```csharp
>BoundingBox2D Of(Point2D[] points)
>```
><b>Summary:</b> Returns the smallest box that contains all the specified points.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`points`&nbsp;&nbsp;-&nbsp;&nbsp;The points to enclose.<br />
>
><b>Returns:</b> The enclosing box; `Atc.Math.Geometry.BoundingBox2D.Empty` when no points are given.
#### Of
>```csharp
>BoundingBox2D Of(IEnumerable<Point2D> points)
>```
><b>Summary:</b> Returns the smallest box that contains all the specified points.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`points`&nbsp;&nbsp;-&nbsp;&nbsp;The points to enclose.<br />
>
><b>Returns:</b> The enclosing box; `Atc.Math.Geometry.BoundingBox2D.Empty` when no points are given.
### Properties

#### Center
>```csharp
>Center
>```
><b>Summary:</b> Gets the center of the box (not meaningful for an empty box).
#### Height
>```csharp
>Height
>```
><b>Summary:</b> Gets the size along y, or 0 when the box is empty.
#### IsEmpty
>```csharp
>IsEmpty
>```
><b>Summary:</b> Gets a value indicating whether the box contains nothing (a minimum is larger than its maximum).
#### Max
>```csharp
>Max
>```
><b>Summary:</b> Gets the corner with the largest coordinates.
#### MaxX
>```csharp
>MaxX
>```
><b>Summary:</b> The largest x value.
#### MaxY
>```csharp
>MaxY
>```
><b>Summary:</b> The largest y value.
#### Min
>```csharp
>Min
>```
><b>Summary:</b> Gets the corner with the smallest coordinates.
#### MinX
>```csharp
>MinX
>```
><b>Summary:</b> The smallest x value.
#### MinY
>```csharp
>MinY
>```
><b>Summary:</b> The smallest y value.
#### Width
>```csharp
>Width
>```
><b>Summary:</b> Gets the size along x, or 0 when the box is empty.
### Methods

#### Contains
>```csharp
>bool Contains(Point2D point)
>```
><b>Summary:</b> Determines whether a point lies inside the box or on its edge.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to test.<br />
>
><b>Returns:</b> <see langword="true" /> if the point is inside or on the edge; otherwise, <see langword="false" />.
#### Contains
>```csharp
>bool Contains(BoundingBox2D other)
>```
><b>Summary:</b> Determines whether a point lies inside the box or on its edge.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to test.<br />
>
><b>Returns:</b> <see langword="true" /> if the point is inside or on the edge; otherwise, <see langword="false" />.
#### Deconstruct
>```csharp
>void Deconstruct(out double MinX, out double MinY, out double MaxX, out double MaxY)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(BoundingBox2D other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### Include
>```csharp
>BoundingBox2D Include(Point2D point)
>```
><b>Summary:</b> Returns the smallest box that contains both this box and a point.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to include.<br />
>
><b>Returns:</b> The grown box.
#### Inflate
>```csharp
>BoundingBox2D Inflate(double amount)
>```
><b>Summary:</b> Returns the box grown by an amount on every side; a negative amount shrinks it.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`amount`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to add on each side.<br />
>
><b>Returns:</b> The inflated box; an empty box stays empty.
#### Intersects
>```csharp
>bool Intersects(BoundingBox2D other)
>```
><b>Summary:</b> Determines whether this box and another box overlap or touch.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The box to test.<br />
>
><b>Returns:</b> <see langword="true" /> if the boxes share at least one point; otherwise, <see langword="false" />.
#### ToString
>```csharp
>string ToString()
>```
#### Union
>```csharp
>BoundingBox2D Union(BoundingBox2D other)
>```
><b>Summary:</b> Returns the smallest box that contains both this box and another box.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The other box.<br />
>
><b>Returns:</b> The combined box; an empty box adds nothing.

<br />

## BoundingBox3D
Represents an axis-aligned box in 3-D space.
><b>Remarks:</b> Use `Atc.Math.Geometry.BoundingBox3D.Empty` as the starting point when collecting points: `default(BoundingBox3D)` is the single point (0, 0, 0), not an empty box.

>```csharp
>public struct BoundingBox3D : IEquatable<BoundingBox3D>
>```

### Static Properties

#### Empty
>```csharp
>Empty
>```
><b>Summary:</b> Gets a box that contains nothing. Including a point or taking the union with another box returns that point or box.
### Static Methods

#### Of
>```csharp
>BoundingBox3D Of(Point3D[] points)
>```
><b>Summary:</b> Returns the smallest box that contains all the specified points.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`points`&nbsp;&nbsp;-&nbsp;&nbsp;The points to enclose.<br />
>
><b>Returns:</b> The enclosing box; `Atc.Math.Geometry.BoundingBox3D.Empty` when no points are given.
#### Of
>```csharp
>BoundingBox3D Of(IEnumerable<Point3D> points)
>```
><b>Summary:</b> Returns the smallest box that contains all the specified points.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`points`&nbsp;&nbsp;-&nbsp;&nbsp;The points to enclose.<br />
>
><b>Returns:</b> The enclosing box; `Atc.Math.Geometry.BoundingBox3D.Empty` when no points are given.
### Properties

#### Center
>```csharp
>Center
>```
><b>Summary:</b> Gets the center of the box (not meaningful for an empty box).
#### Depth
>```csharp
>Depth
>```
><b>Summary:</b> Gets the size along z, or 0 when the box is empty.
#### Height
>```csharp
>Height
>```
><b>Summary:</b> Gets the size along y, or 0 when the box is empty.
#### IsEmpty
>```csharp
>IsEmpty
>```
><b>Summary:</b> Gets a value indicating whether the box contains nothing (a minimum is larger than its maximum).
#### Max
>```csharp
>Max
>```
><b>Summary:</b> Gets the corner with the largest coordinates.
#### MaxX
>```csharp
>MaxX
>```
><b>Summary:</b> The largest x value.
#### MaxY
>```csharp
>MaxY
>```
><b>Summary:</b> The largest y value.
#### MaxZ
>```csharp
>MaxZ
>```
><b>Summary:</b> The largest z value.
#### Min
>```csharp
>Min
>```
><b>Summary:</b> Gets the corner with the smallest coordinates.
#### MinX
>```csharp
>MinX
>```
><b>Summary:</b> The smallest x value.
#### MinY
>```csharp
>MinY
>```
><b>Summary:</b> The smallest y value.
#### MinZ
>```csharp
>MinZ
>```
><b>Summary:</b> The smallest z value.
#### Width
>```csharp
>Width
>```
><b>Summary:</b> Gets the size along x, or 0 when the box is empty.
### Methods

#### Contains
>```csharp
>bool Contains(Point3D point)
>```
><b>Summary:</b> Determines whether a point lies inside the box or on its surface.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to test.<br />
>
><b>Returns:</b> <see langword="true" /> if the point is inside or on the surface; otherwise, <see langword="false" />.
#### Deconstruct
>```csharp
>void Deconstruct(out double MinX, out double MinY, out double MinZ, out double MaxX, out double MaxY, out double MaxZ)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(BoundingBox3D other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### Include
>```csharp
>BoundingBox3D Include(Point3D point)
>```
><b>Summary:</b> Returns the smallest box that contains both this box and a point.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to include.<br />
>
><b>Returns:</b> The grown box.
#### Inflate
>```csharp
>BoundingBox3D Inflate(double amount)
>```
><b>Summary:</b> Returns the box grown by an amount on every side; a negative amount shrinks it.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`amount`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to add on each side.<br />
>
><b>Returns:</b> The inflated box; an empty box stays empty.
#### Intersects
>```csharp
>bool Intersects(BoundingBox3D other)
>```
><b>Summary:</b> Determines whether this box and another box overlap or touch.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The box to test.<br />
>
><b>Returns:</b> <see langword="true" /> if the boxes share at least one point; otherwise, <see langword="false" />.
#### ToString
>```csharp
>string ToString()
>```
#### Union
>```csharp
>BoundingBox3D Union(BoundingBox3D other)
>```
><b>Summary:</b> Returns the smallest box that contains both this box and another box.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`other`&nbsp;&nbsp;-&nbsp;&nbsp;The other box.<br />
>
><b>Returns:</b> The combined box; an empty box adds nothing.

<br />

## CircleHelper
Provides utility methods for performing geometric calculations on circles.

>```csharp
>public static class CircleHelper
>```

### Static Fields

#### MaxArcPointSteps
>```csharp
>int MaxArcPointSteps
>```
><b>Summary:</b> The largest number of steps `Atc.Math.Geometry.CircleHelper.ArcPoints(Atc.Point2D,System.Double,System.Double,System.Double,System.Boolean,System.Double)` creates, which guards against huge sweeps or tiny step angles.
### Static Methods

#### ArcCenter
>```csharp
>Point2D ArcCenter(Point2D start, double headingDegrees, double radius, bool turnLeft)
>```
><b>Summary:</b> Returns the center of the circle for an arc that starts at a point with a heading (mathematical convention: 0 degrees along +x, increasing counter-clockwise).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start point of the arc.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading at the start point, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the arc; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; if the arc turns left (counter-clockwise);  to turn right.<br />
>
><b>Returns:</b> The center point, at `radius` from `start`, perpendicular to the heading.
#### ArcEndHeading
>```csharp
>double ArcEndHeading(double headingDegrees, double sweepDegrees, bool turnLeft)
>```
><b>Summary:</b> Returns the heading at the end of an arc.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading at the start of the arc, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sweepDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The central angle of the arc, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; if the arc turns left (counter-clockwise);  to turn right.<br />
>
><b>Returns:</b> The end heading in the range [0, 360).
#### ArcLength
>```csharp
>double ArcLength(double radius, double angle)
>```
><b>Summary:</b> Calculates the arc length of a circular arc given the radius and central angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the circle.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angle`&nbsp;&nbsp;-&nbsp;&nbsp;The central angle in degrees.<br />
>
><b>Returns:</b> The length of the arc.
#### ArcPoint
>```csharp
>Point2D ArcPoint(Point2D start, double headingDegrees, double radius, double sweepDegrees, bool turnLeft)
>```
><b>Summary:</b> Returns the point reached after following an arc for a sweep angle, from a start point with a heading (mathematical convention: 0 degrees along +x, increasing counter-clockwise).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start point of the arc.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading at the start point, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the arc; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sweepDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;How far to follow the arc, as a central angle in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; if the arc turns left (counter-clockwise);  to turn right.<br />
>
><b>Returns:</b> The point on the arc.
#### ArcPoints
>```csharp
>IReadOnlyList<Point2D> ArcPoints(Point2D start, double headingDegrees, double radius, double sweepDegrees, bool turnLeft, double maxStepDegrees)
>```
><b>Summary:</b> Returns evenly spaced points along an arc, for example to draw it as a polyline.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start point of the arc.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading at the start point, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the arc; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sweepDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The central angle of the arc, in degrees; must be zero or positive.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; if the arc turns left (counter-clockwise);  to turn right.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`maxStepDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The largest angle between two neighboring points; must be greater than 0.<br />
>
><b>Returns:</b> The start point, the end point and the points between them: at least 2 points, with at most `maxStepDegrees` between neighbors.
#### Area
>```csharp
>double Area(double radius)
>```
><b>Summary:</b> Calculates the area of a circle given its radius.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the circle.<br />
>
><b>Returns:</b> The area of the circle (π * r²).
#### ChordLength
>```csharp
>double ChordLength(double radius, double angle)
>```
><b>Summary:</b> Calculates the chord length of a circular arc given the radius and central angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the circle.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angle`&nbsp;&nbsp;-&nbsp;&nbsp;The central angle in degrees.<br />
>
><b>Returns:</b> The straight-line distance between the endpoints of the arc.
#### Circumference
>```csharp
>double Circumference(double radius)
>```
><b>Summary:</b> Calculates the circumference of a circle given its radius.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the circle.<br />
>
><b>Returns:</b> The circumference of the circle (2πr).
#### RadiusFromChordAndSagitta
>```csharp
>double RadiusFromChordAndSagitta(double chordLength, double sagitta)
>```
><b>Summary:</b> Calculates the radius of a circle from the chord of an arc and the sagitta (arc height) over that chord.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`chordLength`&nbsp;&nbsp;-&nbsp;&nbsp;The straight-line distance between the ends of the arc.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sagitta`&nbsp;&nbsp;-&nbsp;&nbsp;The arc height over the middle of the chord; must be greater than 0.<br />
>
><b>Returns:</b> The radius, s / 2 + c² / (8s).
#### Sagitta
>```csharp
>double Sagitta(double radius, double sweepDegrees)
>```
><b>Summary:</b> Calculates the sagitta (the arc height): the distance from the middle of the chord to the middle of the arc.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the circle.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sweepDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The central angle of the arc, in degrees.<br />
>
><b>Returns:</b> The sagitta, r * (1 - cos(sweep / 2)).
#### TryGetCircleFromThreePoints
>```csharp
>bool TryGetCircleFromThreePoints(Point2D point1, Point2D point2, Point2D point3, out Point2D center, out double radius)
>```
><b>Summary:</b> Finds the circle that passes through three points.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point1`&nbsp;&nbsp;-&nbsp;&nbsp;The first point.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point2`&nbsp;&nbsp;-&nbsp;&nbsp;The second point.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point3`&nbsp;&nbsp;-&nbsp;&nbsp;The third point.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`center`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the center of the circle; otherwise, the default point.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the radius of the circle; otherwise, 0.<br />
>
><b>Returns:</b> <see langword="true" /> if the circle exists; <see langword="false" /> if the points are collinear or two of them are equal.

<br />

## ClothoidHelper
Calculates points and headings on a clothoid (Euler spiral), the transition curve ("easement") used between a straight and a circular curve in roads and railways: its curvature grows linearly from 0 at the start to 1 / endRadius at the end.
><b>Remarks:</b> Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise).

>```csharp
>public static class ClothoidHelper
>```

### Static Methods

#### HeadingAt
>```csharp
>double HeadingAt(double headingDegrees, double length, double endRadius, double distance, bool turnLeft)
>```
><b>Summary:</b> Returns the heading at a distance along the transition curve.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading at the start (where the curve is straight), in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`length`&nbsp;&nbsp;-&nbsp;&nbsp;The total length of the transition curve; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endRadius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius reached at the end of the transition curve; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`distance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance along the curve from the start, between 0 and .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; if the curve turns left (counter-clockwise);  to turn right.<br />
>
><b>Returns:</b> The heading in the range [0, 360): the start heading turned by distance² / (2 * endRadius * length) radians.
#### PointAt
>```csharp
>Point2D PointAt(Point2D start, double headingDegrees, double length, double endRadius, double distance, bool turnLeft)
>```
><b>Summary:</b> Returns the point at a distance along the transition curve.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`start`&nbsp;&nbsp;-&nbsp;&nbsp;The start point (where the curve is straight).<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading at the start, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`length`&nbsp;&nbsp;-&nbsp;&nbsp;The total length of the transition curve; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`endRadius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius reached at the end of the transition curve; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`distance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance along the curve from the start, between 0 and .<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`turnLeft`&nbsp;&nbsp;-&nbsp;&nbsp; if the curve turns left (counter-clockwise);  to turn right.<br />
>
><b>Returns:</b> The point on the curve, computed by numerical integration (accurate to well below 1e-6 of the length).

<br />

## CubicBezier2D
Represents a cubic Bézier curve in 2-D space, for example a free-form curve drawn by a user.
><b>Remarks:</b> The curve parameter t runs from 0 at `P0` to 1 at `P3`. It is not proportional to the distance along the curve.

>```csharp
>public struct CubicBezier2D : IEquatable<CubicBezier2D>
>```

### Properties

#### Bounds
>```csharp
>Bounds
>```
><b>Summary:</b> Gets the smallest axis-aligned box that contains the curve (not just its control points).
#### P0
>```csharp
>P0
>```
><b>Summary:</b> The start point.
#### P1
>```csharp
>P1
>```
><b>Summary:</b> The first control point; the curve leaves `P0` towards it.
#### P2
>```csharp
>P2
>```
><b>Summary:</b> The second control point; the curve arrives at `P3` from its direction.
#### P3
>```csharp
>P3
>```
><b>Summary:</b> The end point.
### Methods

#### Deconstruct
>```csharp
>void Deconstruct(out Point2D P0, out Point2D P1, out Point2D P2, out Point2D P3)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(CubicBezier2D other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### HeadingAt
>```csharp
>double HeadingAt(double t)
>```
><b>Summary:</b> Returns the direction of travel at a parameter value, in degrees (0 degrees along +x, increasing counter-clockwise).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t`&nbsp;&nbsp;-&nbsp;&nbsp;The curve parameter, from 0 to 1.<br />
>
><b>Returns:</b> The heading in the range [0, 360). Where the tangent has no length (a control point on top of an end point), the heading from `Atc.Math.Geometry.CubicBezier2D.P0` to `Atc.Math.Geometry.CubicBezier2D.P3` is returned.
#### Length
>```csharp
>double Length(int segments = 16)
>```
><b>Summary:</b> Returns the length of the curve, using Gauss-Legendre quadrature.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`segments`&nbsp;&nbsp;-&nbsp;&nbsp;The number of pieces the curve is split into for the integration; more is more accurate. Must be at least 1.<br />
>
><b>Returns:</b> The length of the curve.
#### PointAt
>```csharp
>Point2D PointAt(double t)
>```
><b>Summary:</b> Returns the point on the curve at a parameter value.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t`&nbsp;&nbsp;-&nbsp;&nbsp;The curve parameter: 0 returns , 1 returns .<br />
>
><b>Returns:</b> The point on the curve.
#### Split
>```csharp
>ValueTuple<CubicBezier2D, CubicBezier2D> Split(double t)
>```
><b>Summary:</b> Splits the curve in two at a parameter value (de Casteljau's algorithm). Together the two parts trace exactly the same curve.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t`&nbsp;&nbsp;-&nbsp;&nbsp;The curve parameter to split at, from 0 to 1.<br />
>
><b>Returns:</b> The part from `Atc.Math.Geometry.CubicBezier2D.P0` to the split point and the part from the split point to `Atc.Math.Geometry.CubicBezier2D.P3`.
#### TangentAt
>```csharp
>Point2D TangentAt(double t)
>```
><b>Summary:</b> Returns the derivative of the curve at a parameter value; it points in the direction of travel.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`t`&nbsp;&nbsp;-&nbsp;&nbsp;The curve parameter, from 0 to 1.<br />
>
><b>Returns:</b> The tangent vector (not normalized); its length is the speed along the curve per unit of t.
#### ToString
>```csharp
>string ToString()
>```

<br />

## HelixHelper
Calculates points, lengths and gradients on a helix (a spiral that rises at a constant rate around a vertical axis), for example a spiral ramp or a track that climbs between levels.
><b>Remarks:</b> Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise seen from +z).

>```csharp
>public static class HelixHelper
>```

### Static Methods

#### GradientPercent
>```csharp
>double GradientPercent(double radius, double risePerTurn)
>```
><b>Summary:</b> Returns the gradient of the helix in percent: the rise per turn over the horizontal distance per turn.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the helix; must not be zero.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`risePerTurn`&nbsp;&nbsp;-&nbsp;&nbsp;The height gained per full turn (the pitch).<br />
>
><b>Returns:</b> 100 * risePerTurn / (2πr).
#### LengthPerTurn
>```csharp
>double LengthPerTurn(double radius, double risePerTurn)
>```
><b>Summary:</b> Returns the length of one full turn of the helix, measured along the helix.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the helix.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`risePerTurn`&nbsp;&nbsp;-&nbsp;&nbsp;The height gained per full turn (the pitch).<br />
>
><b>Returns:</b> √((2πr)² + rise²).
#### PointAt
>```csharp
>Point3D PointAt(Point3D center, double radius, double risePerTurn, double startDegrees, double distance, bool counterClockwise)
>```
><b>Summary:</b> Returns the point reached after following the helix for a distance.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`center`&nbsp;&nbsp;-&nbsp;&nbsp;The point on the helix axis at the height where the helix starts.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`radius`&nbsp;&nbsp;-&nbsp;&nbsp;The radius of the helix; must be greater than 0.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`risePerTurn`&nbsp;&nbsp;-&nbsp;&nbsp;The height gained per full turn (the pitch); negative descends.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The angle, seen from the axis, at which the helix starts.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`distance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance along the helix from the start.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`counterClockwise`&nbsp;&nbsp;-&nbsp;&nbsp; to turn counter-clockwise seen from +z;  to turn clockwise.<br />
>
><b>Returns:</b> The point on the helix.

<br />

## IntersectionHelper
Finds where line segments, arcs and boxes meet, for example to detect crossings, check that shapes don't overlap, or select every shape a selection rectangle touches.
><b>Remarks:</b> Every method takes a distance `tolerance`: shapes that come within that distance of each other count as touching.

>```csharp
>public static class IntersectionHelper
>```

### Static Fields

#### DefaultTolerance
>```csharp
>double DefaultTolerance
>```
><b>Summary:</b> The default distance within which two shapes count as touching.
### Static Methods

#### Intersect
>```csharp
>IReadOnlyList<Point2D> Intersect(LineSegment2D first, LineSegment2D second, double tolerance = 1E-09)
>```
><b>Summary:</b> Returns the points where two line segments meet.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`first`&nbsp;&nbsp;-&nbsp;&nbsp;The first segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`second`&nbsp;&nbsp;-&nbsp;&nbsp;The second segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance within which the segments count as touching.<br />
>
><b>Returns:</b> No points when the segments don't meet, one point when they cross or touch, and the two ends of the shared part when they lie on the same line and overlap.
#### Intersect
>```csharp
>IReadOnlyList<Point2D> Intersect(LineSegment2D segment, Arc2D arc, double tolerance = 1E-09)
>```
><b>Summary:</b> Returns the points where two line segments meet.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`first`&nbsp;&nbsp;-&nbsp;&nbsp;The first segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`second`&nbsp;&nbsp;-&nbsp;&nbsp;The second segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance within which the segments count as touching.<br />
>
><b>Returns:</b> No points when the segments don't meet, one point when they cross or touch, and the two ends of the shared part when they lie on the same line and overlap.
#### Intersect
>```csharp
>IReadOnlyList<Point2D> Intersect(Arc2D first, Arc2D second, double tolerance = 1E-09)
>```
><b>Summary:</b> Returns the points where two line segments meet.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`first`&nbsp;&nbsp;-&nbsp;&nbsp;The first segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`second`&nbsp;&nbsp;-&nbsp;&nbsp;The second segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`tolerance`&nbsp;&nbsp;-&nbsp;&nbsp;The distance within which the segments count as touching.<br />
>
><b>Returns:</b> No points when the segments don't meet, one point when they cross or touch, and the two ends of the shared part when they lie on the same line and overlap.
#### Intersects
>```csharp
>bool Intersects(LineSegment2D segment, BoundingBox2D box)
>```
><b>Summary:</b> Determines whether a line segment lies inside a box or crosses or touches its edge.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`segment`&nbsp;&nbsp;-&nbsp;&nbsp;The line segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`box`&nbsp;&nbsp;-&nbsp;&nbsp;The box.<br />
>
><b>Returns:</b> <see langword="true" /> if the segment and the box share at least one point; otherwise, <see langword="false" />.
#### Intersects
>```csharp
>bool Intersects(Arc2D arc, BoundingBox2D box)
>```
><b>Summary:</b> Determines whether a line segment lies inside a box or crosses or touches its edge.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`segment`&nbsp;&nbsp;-&nbsp;&nbsp;The line segment.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`box`&nbsp;&nbsp;-&nbsp;&nbsp;The box.<br />
>
><b>Returns:</b> <see langword="true" /> if the segment and the box share at least one point; otherwise, <see langword="false" />.

<br />

## LineSegment2D
Represents a straight line segment between two points in 2-D space.

>```csharp
>public struct LineSegment2D : IEquatable<LineSegment2D>
>```

### Properties

#### Bounds
>```csharp
>Bounds
>```
><b>Summary:</b> Gets the smallest axis-aligned box that contains the segment.
#### Direction
>```csharp
>Direction
>```
><b>Summary:</b> Gets the unit vector pointing from `Atc.Math.Geometry.LineSegment2D.Start` to `Atc.Math.Geometry.LineSegment2D.End`, or (0, 0) for a zero-length segment.
#### End
>```csharp
>End
>```
><b>Summary:</b> The end point of the segment.
#### HeadingDegrees
>```csharp
>HeadingDegrees
>```
><b>Summary:</b> Gets the heading from `Atc.Math.Geometry.LineSegment2D.Start` to `Atc.Math.Geometry.LineSegment2D.End` in degrees (0 degrees along +x, increasing counter-clockwise), in the range [0, 360).
#### Length
>```csharp
>Length
>```
><b>Summary:</b> Gets the length of the segment.
#### Midpoint
>```csharp
>Midpoint
>```
><b>Summary:</b> Gets the point halfway between `Atc.Math.Geometry.LineSegment2D.Start` and `Atc.Math.Geometry.LineSegment2D.End`.
#### Start
>```csharp
>Start
>```
><b>Summary:</b> The start point of the segment.
### Methods

#### ClosestPoint
>```csharp
>Point2D ClosestPoint(Point2D point)
>```
><b>Summary:</b> Returns the point on the segment that is closest to the specified point.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to project onto the segment.<br />
>
><b>Returns:</b> The closest point on the segment; `Atc.Math.Geometry.LineSegment2D.Start` for a zero-length segment.
#### Deconstruct
>```csharp
>void Deconstruct(out Point2D Start, out Point2D End)
>```
#### DistanceTo
>```csharp
>double DistanceTo(Point2D point)
>```
><b>Summary:</b> Returns the shortest distance from the specified point to the segment.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to measure from.<br />
>
><b>Returns:</b> The distance to the closest point on the segment.
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(LineSegment2D other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### Reverse
>```csharp
>LineSegment2D Reverse()
>```
><b>Summary:</b> Returns the same segment running the other way.
>
><b>Returns:</b> A segment from `Atc.Math.Geometry.LineSegment2D.End` to `Atc.Math.Geometry.LineSegment2D.Start`.
#### ToString
>```csharp
>string ToString()
>```

<br />

## SlopeHelper
Converts between the ways a slope (gradient) is written: percent, degrees and rise over run, and calculates heights and lengths along a constant gradient, for example for ramps, roads or tracks.

>```csharp
>public static class SlopeHelper
>```

### Static Methods

#### DegreesToPercent
>```csharp
>double DegreesToPercent(double degrees)
>```
><b>Summary:</b> Converts a slope angle to a gradient in percent (100 * rise / run).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;The slope angle in degrees, between -90 and 90.<br />
>
><b>Returns:</b> The gradient in percent; negative for a downward slope.
#### HeightAtDistance
>```csharp
>double HeightAtDistance(double startHeight, double gradientPercent, double distance)
>```
><b>Summary:</b> Returns the height reached after a horizontal distance along a constant gradient.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`startHeight`&nbsp;&nbsp;-&nbsp;&nbsp;The height at the start.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`gradientPercent`&nbsp;&nbsp;-&nbsp;&nbsp;The gradient in percent; negative goes down.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`distance`&nbsp;&nbsp;-&nbsp;&nbsp;The horizontal distance from the start.<br />
>
><b>Returns:</b> startHeight + distance * gradientPercent / 100.
#### PercentToDegrees
>```csharp
>double PercentToDegrees(double percent)
>```
><b>Summary:</b> Converts a gradient in percent (100 * rise / run) to an angle.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`percent`&nbsp;&nbsp;-&nbsp;&nbsp;The gradient in percent; 100 % is 45 degrees.<br />
>
><b>Returns:</b> The slope angle in degrees; negative for a downward slope.
#### PercentToRiseOverRun
>```csharp
>double PercentToRiseOverRun(double percent)
>```
><b>Summary:</b> Converts a gradient in percent to rise over run (the change in height per unit of horizontal distance).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`percent`&nbsp;&nbsp;-&nbsp;&nbsp;The gradient in percent.<br />
>
><b>Returns:</b> The rise per unit of run, percent / 100.
#### RiseOverRunToPercent
>```csharp
>double RiseOverRunToPercent(double rise, double run)
>```
><b>Summary:</b> Converts a rise over a horizontal run to a gradient in percent.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`rise`&nbsp;&nbsp;-&nbsp;&nbsp;The change in height.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`run`&nbsp;&nbsp;-&nbsp;&nbsp;The horizontal distance; must not be zero.<br />
>
><b>Returns:</b> The gradient in percent, 100 * rise / run.
#### RunForRise
>```csharp
>double RunForRise(double rise, double gradientPercent)
>```
><b>Summary:</b> Returns the horizontal distance needed to climb (or descend) a height at a constant gradient.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`rise`&nbsp;&nbsp;-&nbsp;&nbsp;The change in height.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`gradientPercent`&nbsp;&nbsp;-&nbsp;&nbsp;The gradient in percent; must not be zero.<br />
>
><b>Returns:</b> The run, rise * 100 / gradientPercent; negative when `rise` and the gradient have opposite signs.

<br />

## Transform2D
Represents a 2-D affine transform (rotation, translation, mirroring and scaling) that can be combined and inverted, for example to place a shape with a position and rotation, or to convert between screen and model coordinates.
><b>Remarks:</b> A point (x, y) maps to (M11 * x + M12 * y + OffsetX, M21 * x + M22 * y + OffsetY). Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise). Use `Atc.Math.Geometry.Transform2D.Identity` rather than `default(Transform2D)`, which maps every point to (0, 0).

>```csharp
>public struct Transform2D : IEquatable<Transform2D>
>```

### Static Properties

#### Identity
>```csharp
>Identity
>```
><b>Summary:</b> Gets the transform that leaves every point where it is.
### Static Methods

#### FromRotationAndTranslation
>```csharp
>Transform2D FromRotationAndTranslation(double rotationDegrees, Point2D translation)
>```
><b>Summary:</b> Creates the transform that places a shape: first rotate it about the origin, then move it to a position.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`rotationDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The rotation angle, in degrees.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`translation`&nbsp;&nbsp;-&nbsp;&nbsp;Where the origin of the shape ends up.<br />
>
><b>Returns:</b> The combined transform.
#### Mirror
>```csharp
>Transform2D Mirror(double axisDegrees)
>```
><b>Summary:</b> Creates a transform that mirrors across a line through the origin.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`axisDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The direction of the mirror line, in degrees (0 mirrors across the x axis, 90 across the y axis).<br />
>
><b>Returns:</b> The mirroring.
#### Mirror
>```csharp
>Transform2D Mirror(Point2D linePoint, double axisDegrees)
>```
><b>Summary:</b> Creates a transform that mirrors across a line through the origin.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`axisDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The direction of the mirror line, in degrees (0 mirrors across the x axis, 90 across the y axis).<br />
>
><b>Returns:</b> The mirroring.
#### Rotation
>```csharp
>Transform2D Rotation(double degrees)
>```
><b>Summary:</b> Creates a transform that rotates about the origin; positive angles turn counter-clockwise.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;The rotation angle, in degrees.<br />
>
><b>Returns:</b> The rotation.
#### Rotation
>```csharp
>Transform2D Rotation(double degrees, Point2D pivot)
>```
><b>Summary:</b> Creates a transform that rotates about the origin; positive angles turn counter-clockwise.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`degrees`&nbsp;&nbsp;-&nbsp;&nbsp;The rotation angle, in degrees.<br />
>
><b>Returns:</b> The rotation.
#### Scale
>```csharp
>Transform2D Scale(double scaleX, double scaleY)
>```
><b>Summary:</b> Creates a transform that scales along the axes; a negative factor also mirrors.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`scaleX`&nbsp;&nbsp;-&nbsp;&nbsp;The factor along x.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`scaleY`&nbsp;&nbsp;-&nbsp;&nbsp;The factor along y.<br />
>
><b>Returns:</b> The scaling.
#### Translation
>```csharp
>Transform2D Translation(double offsetX, double offsetY)
>```
><b>Summary:</b> Creates a transform that moves every point by an offset.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`offsetX`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to move along x.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`offsetY`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to move along y.<br />
>
><b>Returns:</b> The translation.
#### Translation
>```csharp
>Transform2D Translation(Point2D offset)
>```
><b>Summary:</b> Creates a transform that moves every point by an offset.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`offsetX`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to move along x.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`offsetY`&nbsp;&nbsp;-&nbsp;&nbsp;The distance to move along y.<br />
>
><b>Returns:</b> The translation.
### Properties

#### Determinant
>```csharp
>Determinant
>```
><b>Summary:</b> Gets the determinant of the linear part: 1 for a pure rotation, -1 for a mirror, 0 when the transform cannot be inverted.
#### IsMirrored
>```csharp
>IsMirrored
>```
><b>Summary:</b> Gets a value indicating whether the transform mirrors shapes (turns left into right).
#### M11
>```csharp
>M11
>```
><b>Summary:</b> The factor from x to the new x.
#### M12
>```csharp
>M12
>```
><b>Summary:</b> The factor from y to the new x.
#### M21
>```csharp
>M21
>```
><b>Summary:</b> The factor from x to the new y.
#### M22
>```csharp
>M22
>```
><b>Summary:</b> The factor from y to the new y.
#### OffsetX
>```csharp
>OffsetX
>```
><b>Summary:</b> The translation added to the new x.
#### OffsetY
>```csharp
>OffsetY
>```
><b>Summary:</b> The translation added to the new y.
### Methods

#### Apply
>```csharp
>Point2D Apply(Point2D point)
>```
><b>Summary:</b> Transforms a point (rotation, scaling, mirroring and translation).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`point`&nbsp;&nbsp;-&nbsp;&nbsp;The point to transform.<br />
>
><b>Returns:</b> The transformed point.
#### ApplyToHeading
>```csharp
>double ApplyToHeading(double headingDegrees)
>```
><b>Summary:</b> Transforms a heading, for example the direction of travel at the end of a shape.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`headingDegrees`&nbsp;&nbsp;-&nbsp;&nbsp;The heading, in degrees.<br />
>
><b>Returns:</b> The transformed heading in the range [0, 360).
#### ApplyToVector
>```csharp
>Point2D ApplyToVector(Point2D vector)
>```
><b>Summary:</b> Transforms a direction or offset vector: like `Atc.Math.Geometry.Transform2D.Apply(Atc.Point2D)` but without the translation.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`vector`&nbsp;&nbsp;-&nbsp;&nbsp;The vector to transform.<br />
>
><b>Returns:</b> The transformed vector.
#### Deconstruct
>```csharp
>void Deconstruct(out double M11, out double M12, out double M21, out double M22, out double OffsetX, out double OffsetY)
>```
#### Equals
>```csharp
>bool Equals(object obj)
>```
#### Equals
>```csharp
>bool Equals(Transform2D other)
>```
#### GetHashCode
>```csharp
>int GetHashCode()
>```
#### Invert
>```csharp
>Transform2D Invert()
>```
><b>Summary:</b> Returns the transform that undoes this one.
>
><b>Returns:</b> The inverse transform.
#### Then
>```csharp
>Transform2D Then(Transform2D next)
>```
><b>Summary:</b> Combines this transform with another one that is applied afterwards.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`next`&nbsp;&nbsp;-&nbsp;&nbsp;The transform to apply after this one.<br />
>
><b>Returns:</b> A transform equal to applying this transform and then `next`.
#### ToString
>```csharp
>string ToString()
>```
#### TryInvert
>```csharp
>bool TryInvert(out Transform2D inverse)
>```
><b>Summary:</b> Tries to create the transform that undoes this one.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`inverse`&nbsp;&nbsp;-&nbsp;&nbsp;When this method returns , the inverse transform; otherwise, .<br />
>
><b>Returns:</b> <see langword="true" /> if the transform can be inverted; <see langword="false" /> if it collapses shapes to a line or a point.

<br />

## TriangleHelper
The TriangleHelper module contains procedures used to preform math operations on a triangle.

>```csharp
>public static class TriangleHelper
>```

### Static Methods

#### IsSumOfTheAnglesATriangle
>```csharp
>bool IsSumOfTheAnglesATriangle(double? angleA, double? angleB, double? angleC)
>```
><b>Summary:</b> Determines whether [is sum of the angles A triangle] [the specified angle A].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angleA`&nbsp;&nbsp;-&nbsp;&nbsp;The angle A.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angleB`&nbsp;&nbsp;-&nbsp;&nbsp;The angle B.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angleC`&nbsp;&nbsp;-&nbsp;&nbsp;The angle C.<br />
>
><b>Returns:</b> <see langword="true" /> if [is sum of the angles A triangle] [the specified angle A]; otherwise, <see langword="false" />.
#### IsSumOfTheAnglesATriangle
>```csharp
>bool IsSumOfTheAnglesATriangle(double angleA, double angleB, double angleC)
>```
><b>Summary:</b> Determines whether [is sum of the angles A triangle] [the specified angle A].
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angleA`&nbsp;&nbsp;-&nbsp;&nbsp;The angle A.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angleB`&nbsp;&nbsp;-&nbsp;&nbsp;The angle B.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`angleC`&nbsp;&nbsp;-&nbsp;&nbsp;The angle C.<br />
>
><b>Returns:</b> <see langword="true" /> if [is sum of the angles A triangle] [the specified angle A]; otherwise, <see langword="false" />.
#### Pythagorean
>```csharp
>double Pythagorean(double? sideA, double? sideB, double? sideC)
>```
><b>Summary:</b> Calculate the unspecified side (unspecified with NULL).
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sideA`&nbsp;&nbsp;-&nbsp;&nbsp;The side A.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sideB`&nbsp;&nbsp;-&nbsp;&nbsp;The side B.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`sideC`&nbsp;&nbsp;-&nbsp;&nbsp;The side C.<br />
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
