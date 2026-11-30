using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChosenFileApp;
internal class Grade
{
    private int mark;
    public Grade(string subject, int mark)
    {
        Subject = subject;
        Mark = mark;
    }
    public string Subject { get; set; }
    public int Mark
    {
        get => mark;
        set
        {
            if (value < 1 || value > 5)
                throw new ArgumentException("Grade value has to be between 1-5!");
            mark = value;
        }
    }
}
