using System.Numerics;
using System.Resources;

namespace Морской_бой
{
    public partial class Form1 : Form
    {
        PictureBox[,] pictures = new PictureBox[10, 10];
        PictureBox[,] pictures_enemy = new PictureBox[10, 10];
        int[,] player_ships = new int[10, 10];
        int count = 0;

        int[] ships = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            draw_field();
            enemy_field();
        }

        private void draw_field()
        {
            int x = 50;
            int y = 10;
            for (int i = 0; i < 10; i++) // столбцы
            {
                for (int j = 0; j < 10; j++) // Строки
                {
                    PictureBox new_picture = new PictureBox();
                    new_picture.BackColor = Color.HotPink;
                    new_picture.Location = new Point(x, y);
                    new_picture.Size = new Size(30, 30);
                    new_picture.SizeMode = PictureBoxSizeMode.StretchImage;
                    new_picture.Click += Set_Ship;
                    new_picture.MouseHover += Fill_Cell;
                    new_picture.MouseLeave += Default_Fill_Cell;
                    new_picture.Tag = i + "" + j;
                    Controls.Add(new_picture);
                    pictures[i, j] = new_picture;
                    x += 40;
                }
                y += 40;
                x = 50;
            }
        }

        

        private void Set_Ship(object sender, EventArgs e)
        {
            PictureBox cur_picture = (PictureBox)sender;
            string tag_1 = cur_picture.Tag.ToString();
            int r = tag_1[0] - '0';
            int c = tag_1[1] - '0';

            if (Can_Set_Ship(r, c) == true)
            {
                
                for (int i = 0; i < ships[count]; i++)
                {
                    player_ships[r, c] = 1;
                    
                    pictures[r, c].BackColor = Color.Blue;

                    if (c < 9)
                        c += 1;
                }
                count += 1;
            }


        }
        private void Fill_Cell(object sender, EventArgs e)
        {
            PictureBox cur_picture = (PictureBox)sender;

            string tag_1 = cur_picture.Tag.ToString();
            int r = tag_1[0] - '0';
            int c = tag_1[1] - '0';
            if (player_ships[r, c] == 0)
            {
                for (int i = 0; i < ships[count]; i++)
                {
                    pictures[r, c].BackColor = Color.White;
                    if (c < 9)
                        c += 1;

                }
            }
        }
        private void Default_Fill_Cell(object sender, EventArgs e)
        {

            PictureBox cur_picture = (PictureBox)sender;

            string tag_1 = cur_picture.Tag.ToString();
            int r = tag_1[0] - '0';
            int c = tag_1[1] - '0';
            if (player_ships[r, c] == 0)
            {
                for (int i = 0; i < ships[count]; i++)
                {
                    pictures[r, c].BackColor = Color.HotPink;
                    if (c < 9)
                        c += 1;
                }
            }
        }
        private bool Can_Set_Ship(int r, int c)
            
        {
            if (c <= 10 - ships[count] )
                return true;
            else return false;
        }

        private void Shoot_Enemy(object sender, EventArgs e)
        {
            PictureBox cur_picture = (PictureBox)sender;
            MessageBox.Show(cur_picture.Tag.ToString() + " " + "выстрел");
            string tag_1 = cur_picture.Tag.ToString();
            int r = tag_1[0] - '0';
            int c = tag_1[1] - '0';
        }

        private void enemy_field()
        {
            int x = 500;
            int y = 10;
            for (int i = 0; i < 10; i++) // столбцы
            {
                for (int j = 0; j < 10; j++) // Строки
                {
                    PictureBox new_picture = new PictureBox();
                    new_picture.BackColor = Color.HotPink;
                    new_picture.Location = new Point(x, y);
                    new_picture.Size = new Size(30, 30);
                    new_picture.SizeMode = PictureBoxSizeMode.StretchImage;
                    new_picture.Click += Shoot_Enemy;
                    new_picture.Tag = i + "" + j;
                    Controls.Add(new_picture);
                    pictures_enemy[i, j] = new_picture;
                    x += 40;
                }
                y += 40;
                x = 500;
            }
        }
    }

}
