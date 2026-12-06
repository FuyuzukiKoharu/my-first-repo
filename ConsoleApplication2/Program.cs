using System;
using System.Windows.Forms;

namespace ConsoleApplication2
{
  internal class Program
  {
    public static void Main(string[] args)
    {
        Form myForm;
        Form myForm2;
        myForm = new Form();
        myForm2 = myForm;
        myForm.Text = "My form";
        myForm.ShowDialog();
    }
  }
}