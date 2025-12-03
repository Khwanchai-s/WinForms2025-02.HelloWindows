namespace WinForms.HelloWindows
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool lightMode;
        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Windows Forms!", "Hello");
            lightMode = false;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.YellowGreen;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show("Goodbye!", "Exit");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            this.BackColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            button1.BackColor = Color.DarkBlue;
            button1.ForeColor = Color.White;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            this.Text = textBox1.Text;
            label2.Text = textBox1.Text.Length.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lightMode == true)
            {
                label3.BackColor = Color.Black;
                label3.ForeColor = Color.White;
                lightMode = false;
                button2.BackColor = Color.DarkGray;
            }
            else
            {
                label3.BackColor = Color.White;
                label3.ForeColor = Color.Black;
                lightMode = true;
                button2.BackColor = Color.LightGreen;
            }
        }

        private void btnGo_Click_1(object sender, EventArgs e)
        {
            double radius = 0.00;
            double area = 0.00;
            double circumference = 0.00;
            if (double.TryParse(txtRadius.Text, out radius) && radius >= 0)
            {
                area = Math.PI * Math.Pow(radius, 2);   //พื้นที่วงกลม
                circumference = 2 * Math.PI * radius;   // เส้นรอบวง
                //lblResult.Text = $"พื้นที่วงกลม = {area:F2} \nเส้นรอบวง = {circumference:F2}" // เขียนแบบไหนก็ได้
                lblResult.Text = string.Format("พื้นที่วงกลม = {0:F2} \nเส้นรอบวง = {1:F2}", area, circumference);
            }
            else
            {
                MessageBox.Show("โปรดกรอกข้อมูลตัวเลขรัศมีวงกลม", "ข้อมูลผิดพลาด");
            }
        }
    }
}
