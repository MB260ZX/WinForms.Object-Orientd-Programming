using System;
using System.Collections.Generic;
using System.Text;

namespace WinForms.Object_Orientd_Programming
{
    internal class TextShape
    {
        
        private double _width;
        private double _height;
        private string _letter;
        private string _result;
        public double width
        { get; set; }
        public double height
        { get; set; }
        public string letter
        { get; set; }
        public string result
         { get; set; }
        public TextShape()
        {
            letter = "A";
            width = 0;
            height = 0;
        }
        public TextShape(string Letter, double Width, double Height)
        {
            letter = Letter;
            width = Width;
            height = Height;
        }

        public TextShape(double width, double height)
        {
            letter = "A";
            width = width;
            height = height;
        }

        public void DrawTringle()
        {
            result = "";
            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    result += letter;
                }
                result+="\n";
            }result += Environment.NewLine;
        }

        public void DrawTringle(double Height ,string Letter)
        {
            result = "";
            height = Height;
            letter = Letter;
            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    result += letter;
                }
                result += "\n";
            }
            result += Environment.NewLine;
        }
        public void DrawRectangle()
        {
            result = "";
            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= width; j++)
                {
                    result += letter;
                }
                result += "\n";
            }
            result += Environment.NewLine;
        }
    }
}
