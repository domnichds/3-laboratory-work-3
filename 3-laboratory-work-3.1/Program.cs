using System;

namespace lab03_01
{
    public struct Vector
    {
        public float x;
        public float y;
        public float z;
        public Vector(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        private double get_length()
        {
            return Math.Sqrt(x * x + y * y + z * z);
        }
        public string getInfo()
        {
            return $"({this.x}, {this.y}, {this.z})";
        }
        public static Vector operator+ (Vector v1, Vector v2)
        {
            return new Vector(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
        }
        public static Vector operator* (Vector v1, Vector v2)
        {
            return new Vector(
                v1.y * v2.z - v1.z * v2.y,
                v1.z * v2.x - v1.x * v2.z,
                v1.x * v2.y - v1.y * v2.x);
        }
        public static Vector operator* (Vector v1, int number)
        {
            return new Vector(v1.x * number, v1.y * number, v1.z * number);
        }
        public static bool operator< (Vector v1, Vector v2)
        {
            return v1.get_length() < v2.get_length();
        }
        public static bool operator >(Vector v1, Vector v2)
        {
            return v1.get_length() > v2.get_length();
        }
        public static bool operator <=(Vector v1, Vector v2)
        {
            return v1.get_length() <= v2.get_length();
        }
        public static bool operator >=(Vector v1, Vector v2)
        {
            return v1.get_length() >= v2.get_length();
        }
        public static bool operator== (Vector v1, Vector v2)
        {
            return v1.get_length() == v2.get_length();
        }
        public static bool operator !=(Vector v1, Vector v2)
        {
            return v1.get_length() != v2.get_length();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Vector vec1 = new Vector(1, 3, 5);
            Vector vec2 = new Vector(0, 1, 2);
            Vector sum_vec = vec1 + vec2;
            Vector mult_vec = vec1 * vec2;
            Console.WriteLine(sum_vec.getInfo());
            Console.WriteLine(mult_vec.getInfo());
            Console.WriteLine(vec1 < vec2);
        }
    }
}