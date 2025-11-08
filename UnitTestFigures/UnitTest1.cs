using Tut2_s20123;

namespace UnitTestFigures
{

    public class Tests
    {
        private readonly IShape cube = new Cube(3);
        private readonly IShape sphere = new Sphere(5);
        private readonly IShape rectangle = new Rectangle(4, 6);
        private readonly IShape cylinder = new Cylinder(2, 5);

        //Sphere
        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        //Rectangle
        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(24.000).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0.000).Within(0.001));
        }

        //Cube
        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(cube.CalculateArea(), Is.EqualTo(54.000).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            Assert.That(cube.CalculateVolume(), Is.EqualTo(27.000).Within(0.001));
        }


        //Cylinder
        [Test]
        public void TestCylinderCalculateArea()
        {
            // Area = 2 * π * r * (r + h) = 2 * π * 2 * (2 + 5) = 87.965
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(87.965).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            // Volume = π * r^2 * h = π * 2^2 * 5 = 62.832
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(62.832).Within(0.001));
        }
    }
}