namespace Course_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private Panel panelContainer;
        private Panel panelMain;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            городToolStripMenuItem = new ToolStripMenuItem();
            улицаToolStripMenuItem = new ToolStripMenuItem();
            персоналToolStripMenuItem = new ToolStripMenuItem();
            сотрудникToolStripMenuItem = new ToolStripMenuItem();
            трудоваяКнижкаToolStripMenuItem = new ToolStripMenuItem();
            спецаильностьToolStripMenuItem = new ToolStripMenuItem();
            должностьToolStripMenuItem = new ToolStripMenuItem();
            квалификацияToolStripMenuItem = new ToolStripMenuItem();
            местоРаботыToolStripMenuItem = new ToolStripMenuItem();
            заказыToolStripMenuItem = new ToolStripMenuItem();
            изделияToolStripMenuItem = new ToolStripMenuItem();
            производительToolStripMenuItem = new ToolStripMenuItem();
            странаToolStripMenuItem = new ToolStripMenuItem();
            маркаToolStripMenuItem = new ToolStripMenuItem();
            типToolStripMenuItem = new ToolStripMenuItem();
            изделиеToolStripMenuItem = new ToolStripMenuItem();
            запчастиToolStripMenuItem = new ToolStripMenuItem();
            маркаToolStripMenuItem1 = new ToolStripMenuItem();
            запчастиToolStripMenuItem1 = new ToolStripMenuItem();
            заказToolStripMenuItem = new ToolStripMenuItem();
            заказToolStripMenuItem1 = new ToolStripMenuItem();
            изделияяВЗаказеToolStripMenuItem = new ToolStripMenuItem();
            запчастиВЗаказеToolStripMenuItem = new ToolStripMenuItem();
            неисправностиВЗаказеToolStripMenuItem = new ToolStripMenuItem();
            неисправностьToolStripMenuItem = new ToolStripMenuItem();
            клиентыToolStripMenuItem = new ToolStripMenuItem();
            физЛицаToolStripMenuItem = new ToolStripMenuItem();
            юрЛицаToolStripMenuItem = new ToolStripMenuItem();
            дисконтнаяКартаToolStripMenuItem = new ToolStripMenuItem();
            организацииToolStripMenuItem = new ToolStripMenuItem();
            банкToolStripMenuItem = new ToolStripMenuItem();
            договорToolStripMenuItem = new ToolStripMenuItem();
            организацииToolStripMenuItem1 = new ToolStripMenuItem();
            документыToolStripMenuItem = new ToolStripMenuItem();
            sQLToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            руководствоПользователяToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            разноеToolStripMenuItem = new ToolStripMenuItem();
            настрйокиToolStripMenuItem = new ToolStripMenuItem();
            сменитьПарольToolStripMenuItem = new ToolStripMenuItem();
            аналитикаToolStripMenuItem = new ToolStripMenuItem();
            panelContainer = new Panel();
            panelMain = new Panel();
            btnExit = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, персоналToolStripMenuItem, заказыToolStripMenuItem, организацииToolStripMenuItem, документыToolStripMenuItem, справкаToolStripMenuItem, разноеToolStripMenuItem, аналитикаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1533, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.BackColor = Color.LightGreen;
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { городToolStripMenuItem, улицаToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // городToolStripMenuItem
            // 
            городToolStripMenuItem.BackColor = Color.LightGreen;
            городToolStripMenuItem.Name = "городToolStripMenuItem";
            городToolStripMenuItem.Size = new Size(135, 26);
            городToolStripMenuItem.Text = "Город";
            городToolStripMenuItem.Click += городToolStripMenuItem_Click;
            // 
            // улицаToolStripMenuItem
            // 
            улицаToolStripMenuItem.BackColor = Color.PaleGreen;
            улицаToolStripMenuItem.Name = "улицаToolStripMenuItem";
            улицаToolStripMenuItem.Size = new Size(135, 26);
            улицаToolStripMenuItem.Text = "Улица";
            улицаToolStripMenuItem.Click += улицаToolStripMenuItem_Click;
            // 
            // персоналToolStripMenuItem
            // 
            персоналToolStripMenuItem.BackColor = Color.LightGreen;
            персоналToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сотрудникToolStripMenuItem, трудоваяКнижкаToolStripMenuItem, спецаильностьToolStripMenuItem, должностьToolStripMenuItem, квалификацияToolStripMenuItem, местоРаботыToolStripMenuItem });
            персоналToolStripMenuItem.Name = "персоналToolStripMenuItem";
            персоналToolStripMenuItem.Size = new Size(92, 24);
            персоналToolStripMenuItem.Text = "Персонал";
            // 
            // сотрудникToolStripMenuItem
            // 
            сотрудникToolStripMenuItem.BackColor = Color.LightGreen;
            сотрудникToolStripMenuItem.Name = "сотрудникToolStripMenuItem";
            сотрудникToolStripMenuItem.Size = new Size(212, 26);
            сотрудникToolStripMenuItem.Text = "Сотрудник";
            сотрудникToolStripMenuItem.Click += сотрудникToolStripMenuItem_Click;
            // 
            // трудоваяКнижкаToolStripMenuItem
            // 
            трудоваяКнижкаToolStripMenuItem.BackColor = Color.LightGreen;
            трудоваяКнижкаToolStripMenuItem.Name = "трудоваяКнижкаToolStripMenuItem";
            трудоваяКнижкаToolStripMenuItem.Size = new Size(212, 26);
            трудоваяКнижкаToolStripMenuItem.Text = "Трудовая книжка";
            трудоваяКнижкаToolStripMenuItem.Click += трудоваяКнижкаToolStripMenuItem_Click;
            // 
            // спецаильностьToolStripMenuItem
            // 
            спецаильностьToolStripMenuItem.BackColor = Color.LightGreen;
            спецаильностьToolStripMenuItem.Name = "спецаильностьToolStripMenuItem";
            спецаильностьToolStripMenuItem.Size = new Size(212, 26);
            спецаильностьToolStripMenuItem.Text = "Спецаильность";
            спецаильностьToolStripMenuItem.Click += спецаильностьToolStripMenuItem_Click;
            // 
            // должностьToolStripMenuItem
            // 
            должностьToolStripMenuItem.BackColor = Color.LightGreen;
            должностьToolStripMenuItem.Name = "должностьToolStripMenuItem";
            должностьToolStripMenuItem.Size = new Size(212, 26);
            должностьToolStripMenuItem.Text = "Должность";
            должностьToolStripMenuItem.Click += должностьToolStripMenuItem_Click;
            // 
            // квалификацияToolStripMenuItem
            // 
            квалификацияToolStripMenuItem.BackColor = Color.LightGreen;
            квалификацияToolStripMenuItem.Name = "квалификацияToolStripMenuItem";
            квалификацияToolStripMenuItem.Size = new Size(212, 26);
            квалификацияToolStripMenuItem.Text = "Квалификация";
            квалификацияToolStripMenuItem.Click += квалификацияToolStripMenuItem_Click;
            // 
            // местоРаботыToolStripMenuItem
            // 
            местоРаботыToolStripMenuItem.BackColor = Color.LightGreen;
            местоРаботыToolStripMenuItem.Name = "местоРаботыToolStripMenuItem";
            местоРаботыToolStripMenuItem.Size = new Size(212, 26);
            местоРаботыToolStripMenuItem.Text = "Место работы";
            местоРаботыToolStripMenuItem.Click += местоРаботыToolStripMenuItem_Click;
            // 
            // заказыToolStripMenuItem
            // 
            заказыToolStripMenuItem.BackColor = Color.LightGreen;
            заказыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { изделияToolStripMenuItem, запчастиToolStripMenuItem, заказToolStripMenuItem, неисправностьToolStripMenuItem, клиентыToolStripMenuItem });
            заказыToolStripMenuItem.Name = "заказыToolStripMenuItem";
            заказыToolStripMenuItem.Size = new Size(72, 24);
            заказыToolStripMenuItem.Text = "Заказы";
            // 
            // изделияToolStripMenuItem
            // 
            изделияToolStripMenuItem.BackColor = Color.LightGreen;
            изделияToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { производительToolStripMenuItem, странаToolStripMenuItem, маркаToolStripMenuItem, типToolStripMenuItem, изделиеToolStripMenuItem });
            изделияToolStripMenuItem.Name = "изделияToolStripMenuItem";
            изделияToolStripMenuItem.Size = new Size(200, 26);
            изделияToolStripMenuItem.Text = "Изделия";
            // 
            // производительToolStripMenuItem
            // 
            производительToolStripMenuItem.BackColor = Color.LightGreen;
            производительToolStripMenuItem.Name = "производительToolStripMenuItem";
            производительToolStripMenuItem.Size = new Size(201, 26);
            производительToolStripMenuItem.Text = "Производитель";
            производительToolStripMenuItem.Click += производительToolStripMenuItem_Click;
            // 
            // странаToolStripMenuItem
            // 
            странаToolStripMenuItem.BackColor = Color.LightGreen;
            странаToolStripMenuItem.Name = "странаToolStripMenuItem";
            странаToolStripMenuItem.Size = new Size(201, 26);
            странаToolStripMenuItem.Text = "Страна";
            странаToolStripMenuItem.Click += странаToolStripMenuItem_Click;
            // 
            // маркаToolStripMenuItem
            // 
            маркаToolStripMenuItem.BackColor = Color.LightGreen;
            маркаToolStripMenuItem.Name = "маркаToolStripMenuItem";
            маркаToolStripMenuItem.Size = new Size(201, 26);
            маркаToolStripMenuItem.Text = "Марка";
            маркаToolStripMenuItem.Click += маркаToolStripMenuItem_Click;
            // 
            // типToolStripMenuItem
            // 
            типToolStripMenuItem.BackColor = Color.LightGreen;
            типToolStripMenuItem.Name = "типToolStripMenuItem";
            типToolStripMenuItem.Size = new Size(201, 26);
            типToolStripMenuItem.Text = "Тип";
            типToolStripMenuItem.Click += типToolStripMenuItem_Click;
            // 
            // изделиеToolStripMenuItem
            // 
            изделиеToolStripMenuItem.BackColor = Color.LightGreen;
            изделиеToolStripMenuItem.Name = "изделиеToolStripMenuItem";
            изделиеToolStripMenuItem.Size = new Size(201, 26);
            изделиеToolStripMenuItem.Text = "Изделие";
            изделиеToolStripMenuItem.Click += изделиеToolStripMenuItem_Click;
            // 
            // запчастиToolStripMenuItem
            // 
            запчастиToolStripMenuItem.BackColor = Color.LightGreen;
            запчастиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { маркаToolStripMenuItem1, запчастиToolStripMenuItem1 });
            запчастиToolStripMenuItem.Name = "запчастиToolStripMenuItem";
            запчастиToolStripMenuItem.Size = new Size(200, 26);
            запчастиToolStripMenuItem.Text = "Запчасти";
            // 
            // маркаToolStripMenuItem1
            // 
            маркаToolStripMenuItem1.BackColor = Color.LightGreen;
            маркаToolStripMenuItem1.Name = "маркаToolStripMenuItem1";
            маркаToolStripMenuItem1.Size = new Size(155, 26);
            маркаToolStripMenuItem1.Text = "Марка";
            маркаToolStripMenuItem1.Click += маркаToolStripMenuItem1_Click;
            // 
            // запчастиToolStripMenuItem1
            // 
            запчастиToolStripMenuItem1.BackColor = Color.LightGreen;
            запчастиToolStripMenuItem1.Name = "запчастиToolStripMenuItem1";
            запчастиToolStripMenuItem1.Size = new Size(155, 26);
            запчастиToolStripMenuItem1.Text = "Запчасти";
            запчастиToolStripMenuItem1.Click += запчастиToolStripMenuItem1_Click;
            // 
            // заказToolStripMenuItem
            // 
            заказToolStripMenuItem.BackColor = Color.LightGreen;
            заказToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { заказToolStripMenuItem1, изделияяВЗаказеToolStripMenuItem, запчастиВЗаказеToolStripMenuItem, неисправностиВЗаказеToolStripMenuItem });
            заказToolStripMenuItem.Name = "заказToolStripMenuItem";
            заказToolStripMenuItem.Size = new Size(200, 26);
            заказToolStripMenuItem.Text = "Заказ";
            // 
            // заказToolStripMenuItem1
            // 
            заказToolStripMenuItem1.BackColor = Color.LightGreen;
            заказToolStripMenuItem1.Name = "заказToolStripMenuItem1";
            заказToolStripMenuItem1.Size = new Size(262, 26);
            заказToolStripMenuItem1.Text = "Заказ";
            заказToolStripMenuItem1.Click += заказToolStripMenuItem1_Click;
            // 
            // изделияяВЗаказеToolStripMenuItem
            // 
            изделияяВЗаказеToolStripMenuItem.BackColor = Color.LightGreen;
            изделияяВЗаказеToolStripMenuItem.Name = "изделияяВЗаказеToolStripMenuItem";
            изделияяВЗаказеToolStripMenuItem.Size = new Size(262, 26);
            изделияяВЗаказеToolStripMenuItem.Text = "Изделияя в заказе";
            изделияяВЗаказеToolStripMenuItem.Click += изделияяВЗаказеToolStripMenuItem_Click;
            // 
            // запчастиВЗаказеToolStripMenuItem
            // 
            запчастиВЗаказеToolStripMenuItem.BackColor = Color.LightGreen;
            запчастиВЗаказеToolStripMenuItem.Name = "запчастиВЗаказеToolStripMenuItem";
            запчастиВЗаказеToolStripMenuItem.Size = new Size(262, 26);
            запчастиВЗаказеToolStripMenuItem.Text = "Запчасти в заказе";
            запчастиВЗаказеToolStripMenuItem.Click += запчастиВЗаказеToolStripMenuItem_Click;
            // 
            // неисправностиВЗаказеToolStripMenuItem
            // 
            неисправностиВЗаказеToolStripMenuItem.BackColor = Color.LightGreen;
            неисправностиВЗаказеToolStripMenuItem.Name = "неисправностиВЗаказеToolStripMenuItem";
            неисправностиВЗаказеToolStripMenuItem.Size = new Size(262, 26);
            неисправностиВЗаказеToolStripMenuItem.Text = "Неисправности в заказе";
            неисправностиВЗаказеToolStripMenuItem.Click += неисправностиВЗаказеToolStripMenuItem_Click;
            // 
            // неисправностьToolStripMenuItem
            // 
            неисправностьToolStripMenuItem.BackColor = Color.LightGreen;
            неисправностьToolStripMenuItem.Name = "неисправностьToolStripMenuItem";
            неисправностьToolStripMenuItem.Size = new Size(200, 26);
            неисправностьToolStripMenuItem.Text = "Неисправность";
            неисправностьToolStripMenuItem.Click += неисправностьToolStripMenuItem_Click;
            // 
            // клиентыToolStripMenuItem
            // 
            клиентыToolStripMenuItem.BackColor = Color.LightGreen;
            клиентыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { физЛицаToolStripMenuItem, юрЛицаToolStripMenuItem, дисконтнаяКартаToolStripMenuItem });
            клиентыToolStripMenuItem.Name = "клиентыToolStripMenuItem";
            клиентыToolStripMenuItem.Size = new Size(200, 26);
            клиентыToolStripMenuItem.Text = "Клиенты";
            // 
            // физЛицаToolStripMenuItem
            // 
            физЛицаToolStripMenuItem.BackColor = Color.LightGreen;
            физЛицаToolStripMenuItem.Name = "физЛицаToolStripMenuItem";
            физЛицаToolStripMenuItem.Size = new Size(216, 26);
            физЛицаToolStripMenuItem.Text = "Физ лица";
            физЛицаToolStripMenuItem.Click += физЛицаToolStripMenuItem_Click;
            // 
            // юрЛицаToolStripMenuItem
            // 
            юрЛицаToolStripMenuItem.BackColor = Color.LightGreen;
            юрЛицаToolStripMenuItem.Name = "юрЛицаToolStripMenuItem";
            юрЛицаToolStripMenuItem.Size = new Size(216, 26);
            юрЛицаToolStripMenuItem.Text = "Юр лица";
            юрЛицаToolStripMenuItem.Click += юрЛицаToolStripMenuItem_Click;
            // 
            // дисконтнаяКартаToolStripMenuItem
            // 
            дисконтнаяКартаToolStripMenuItem.BackColor = Color.LightGreen;
            дисконтнаяКартаToolStripMenuItem.Name = "дисконтнаяКартаToolStripMenuItem";
            дисконтнаяКартаToolStripMenuItem.Size = new Size(216, 26);
            дисконтнаяКартаToolStripMenuItem.Text = "Дисконтная карта";
            дисконтнаяКартаToolStripMenuItem.Click += дисконтнаяКартаToolStripMenuItem_Click;
            // 
            // организацииToolStripMenuItem
            // 
            организацииToolStripMenuItem.BackColor = Color.LightGreen;
            организацииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { банкToolStripMenuItem, договорToolStripMenuItem, организацииToolStripMenuItem1 });
            организацииToolStripMenuItem.Name = "организацииToolStripMenuItem";
            организацииToolStripMenuItem.Size = new Size(117, 24);
            организацииToolStripMenuItem.Text = "Организации";
            // 
            // банкToolStripMenuItem
            // 
            банкToolStripMenuItem.BackColor = Color.LightGreen;
            банкToolStripMenuItem.Name = "банкToolStripMenuItem";
            банкToolStripMenuItem.Size = new Size(186, 26);
            банкToolStripMenuItem.Text = "Банк";
            банкToolStripMenuItem.Click += банкToolStripMenuItem_Click;
            // 
            // договорToolStripMenuItem
            // 
            договорToolStripMenuItem.BackColor = Color.LightGreen;
            договорToolStripMenuItem.Name = "договорToolStripMenuItem";
            договорToolStripMenuItem.Size = new Size(186, 26);
            договорToolStripMenuItem.Text = "Договор";
            договорToolStripMenuItem.Click += договорToolStripMenuItem_Click;
            // 
            // организацииToolStripMenuItem1
            // 
            организацииToolStripMenuItem1.BackColor = Color.LightGreen;
            организацииToolStripMenuItem1.Name = "организацииToolStripMenuItem1";
            организацииToolStripMenuItem1.Size = new Size(186, 26);
            организацииToolStripMenuItem1.Text = "Организации";
            // 
            // документыToolStripMenuItem
            // 
            документыToolStripMenuItem.BackColor = Color.LightGreen;
            документыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sQLToolStripMenuItem });
            документыToolStripMenuItem.Name = "документыToolStripMenuItem";
            документыToolStripMenuItem.Size = new Size(101, 24);
            документыToolStripMenuItem.Text = "Документы";
            // 
            // sQLToolStripMenuItem
            // 
            sQLToolStripMenuItem.BackColor = Color.LightGreen;
            sQLToolStripMenuItem.Name = "sQLToolStripMenuItem";
            sQLToolStripMenuItem.Size = new Size(118, 26);
            sQLToolStripMenuItem.Text = "SQL";
            sQLToolStripMenuItem.Click += sQLToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.BackColor = Color.LightGreen;
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { руководствоПользователяToolStripMenuItem, оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(81, 24);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // руководствоПользователяToolStripMenuItem
            // 
            руководствоПользователяToolStripMenuItem.BackColor = Color.LightGreen;
            руководствоПользователяToolStripMenuItem.Name = "руководствоПользователяToolStripMenuItem";
            руководствоПользователяToolStripMenuItem.Size = new Size(278, 26);
            руководствоПользователяToolStripMenuItem.Text = "Руководство пользователя";
            руководствоПользователяToolStripMenuItem.Click += руководствоПользователяToolStripMenuItem_Click;
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.BackColor = Color.LightGreen;
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(278, 26);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // разноеToolStripMenuItem
            // 
            разноеToolStripMenuItem.BackColor = Color.LightGreen;
            разноеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { настрйокиToolStripMenuItem, сменитьПарольToolStripMenuItem });
            разноеToolStripMenuItem.Name = "разноеToolStripMenuItem";
            разноеToolStripMenuItem.Size = new Size(72, 24);
            разноеToolStripMenuItem.Text = "Разное";
            // 
            // настрйокиToolStripMenuItem
            // 
            настрйокиToolStripMenuItem.BackColor = Color.LightGreen;
            настрйокиToolStripMenuItem.Name = "настрйокиToolStripMenuItem";
            настрйокиToolStripMenuItem.Size = new Size(207, 26);
            настрйокиToolStripMenuItem.Text = "Настрйоки";
            настрйокиToolStripMenuItem.Click += настрйокиToolStripMenuItem_Click;
            // 
            // сменитьПарольToolStripMenuItem
            // 
            сменитьПарольToolStripMenuItem.BackColor = Color.LightGreen;
            сменитьПарольToolStripMenuItem.Name = "сменитьПарольToolStripMenuItem";
            сменитьПарольToolStripMenuItem.Size = new Size(207, 26);
            сменитьПарольToolStripMenuItem.Text = "Сменить пароль";
            сменитьПарольToolStripMenuItem.Click += сменитьПарольToolStripMenuItem_Click;
            // 
            // аналитикаToolStripMenuItem
            // 
            аналитикаToolStripMenuItem.BackColor = Color.PaleGreen;
            аналитикаToolStripMenuItem.Name = "аналитикаToolStripMenuItem";
            аналитикаToolStripMenuItem.Size = new Size(97, 24);
            аналитикаToolStripMenuItem.Text = "Аналитика";
            аналитикаToolStripMenuItem.Click += аналитикаToolStripMenuItem_Click;
            // 
            // panelContainer
            // 
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 28);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1200, 672);
            panelContainer.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.Gray;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 28);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1533, 672);
            panelMain.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExit.BackColor = Color.LightGreen;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Location = new Point(1486, 0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(47, 29);
            btnExit.TabIndex = 0;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            BackColor = Color.MediumSlateBlue;
            ClientSize = new Size(1533, 700);
            Controls.Add(btnExit);
            Controls.Add(panelMain);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Сервисный центр";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem городToolStripMenuItem;
        private ToolStripMenuItem улицаToolStripMenuItem;
        private ToolStripMenuItem персоналToolStripMenuItem;
        private ToolStripMenuItem сотрудникToolStripMenuItem;
        private ToolStripMenuItem трудоваяКнижкаToolStripMenuItem;
        private ToolStripMenuItem спецаильностьToolStripMenuItem;
        private ToolStripMenuItem должностьToolStripMenuItem;
        private ToolStripMenuItem квалификацияToolStripMenuItem;
        private ToolStripMenuItem местоРаботыToolStripMenuItem;
        private ToolStripMenuItem заказыToolStripMenuItem;
        private ToolStripMenuItem изделияToolStripMenuItem;
        private ToolStripMenuItem производительToolStripMenuItem;
        private ToolStripMenuItem странаToolStripMenuItem;
        private ToolStripMenuItem маркаToolStripMenuItem;
        private ToolStripMenuItem типToolStripMenuItem;
        private ToolStripMenuItem изделиеToolStripMenuItem;
        private ToolStripMenuItem запчастиToolStripMenuItem;
        private ToolStripMenuItem маркаToolStripMenuItem1;
        private ToolStripMenuItem запчастиToolStripMenuItem1;
        private ToolStripMenuItem заказToolStripMenuItem;
        private ToolStripMenuItem заказToolStripMenuItem1;
        private ToolStripMenuItem изделияяВЗаказеToolStripMenuItem;
        private ToolStripMenuItem запчастиВЗаказеToolStripMenuItem;
        private ToolStripMenuItem неисправностиВЗаказеToolStripMenuItem;
        private ToolStripMenuItem неисправностьToolStripMenuItem;
        private ToolStripMenuItem клиентыToolStripMenuItem;
        private ToolStripMenuItem физЛицаToolStripMenuItem;
        private ToolStripMenuItem юрЛицаToolStripMenuItem;
        private ToolStripMenuItem дисконтнаяКартаToolStripMenuItem;
        private ToolStripMenuItem организацииToolStripMenuItem;
        private ToolStripMenuItem банкToolStripMenuItem;
        private ToolStripMenuItem договорToolStripMenuItem;
        private ToolStripMenuItem документыToolStripMenuItem;
        private ToolStripMenuItem sQLToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem руководствоПользователяToolStripMenuItem;
        private ToolStripMenuItem разноеToolStripMenuItem;
        private ToolStripMenuItem настрйокиToolStripMenuItem;
        private ToolStripMenuItem сменитьПарольToolStripMenuItem;
        private ToolStripMenuItem организацииToolStripMenuItem1;
        private ToolStripMenuItem аналитикаToolStripMenuItem;
        private Button btnExit;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
    }

}
