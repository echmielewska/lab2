using System;
using System.Windows.Forms;

namespace lab2;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FoodOrderForm());
    }
}

public class FoodOrderForm : Form
{
    private ListView lvKoszyk;
    private Button btnWybierz;
    private Button btnTransport;
    private Button btnZaplac;
    private Button btnAnuluj;
    private RadioButton rbOpcjaZaplaty1;
    private RadioButton rbOpcjaZaplaty2;
    private RadioButton rbOpcjaZaplaty3;
    private Label lblCena;
    private decimal calkowitaCena = 0;
    private List<string> wybraneOpcjeTransportu = new List<string>();

    public FoodOrderForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Aplikacja do zamawiania jedzenia";
        Size = new System.Drawing.Size(500, 500);

        Label lblKoszyk = new Label
        {
            Text = "Koszyk",
            Location = new System.Drawing.Point(20, 10),
            AutoSize = true,
            Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
        };
        Controls.Add(lblKoszyk);

        lvKoszyk = new ListView
        {
            Location = new System.Drawing.Point(20, 35),
            Size = new System.Drawing.Size(340, 200),
            View = View.Details,
            FullRowSelect = true
        };
        lvKoszyk.Columns.Add("Produkt", 240);
        lvKoszyk.Columns.Add("Cena", 80);
        Controls.Add(lvKoszyk);

        lblCena = new Label
        {
            Text = "Cena: 0.00 zł",
            Location = new System.Drawing.Point(20, 245),
            AutoSize = true,
            Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
        };
        Controls.Add(lblCena);

        btnWybierz = new Button
        {
            Text = "Wybierz",
            Location = new System.Drawing.Point(380, 35),
            Size = new System.Drawing.Size(100, 35)
        };
        btnWybierz.Click += BtnWybierz_Click;
        Controls.Add(btnWybierz);

        btnTransport = new Button
        {
            Text = "Transport",
            Location = new System.Drawing.Point(380, 80),
            Size = new System.Drawing.Size(100, 35)
        };
        btnTransport.Click += BtnTransport_Click;
        Controls.Add(btnTransport);

        btnZaplac = new Button
        {
            Text = "Zapłać",
            Location = new System.Drawing.Point(380, 125),
            Size = new System.Drawing.Size(100, 35)
        };
        btnZaplac.Click += BtnZaplac_Click;
        Controls.Add(btnZaplac);

        btnAnuluj = new Button
        {
            Text = "Anuluj",
            Location = new System.Drawing.Point(380, 170),
            Size = new System.Drawing.Size(100, 35)
        };
        btnAnuluj.Click += BtnAnuluj_Click;
        Controls.Add(btnAnuluj);

        GroupBox gbRadioButton = new GroupBox
        {
            Text = "Opcje zapłaty",
            Location = new System.Drawing.Point(20, 280),
            Size = new System.Drawing.Size(300, 150)
        };
        Controls.Add(gbRadioButton);

        rbOpcjaZaplaty1 = new RadioButton
        {
            Text = "Karta kredytowa",
            Location = new System.Drawing.Point(10, 25),
            AutoSize = true,
            Checked = true
        };
        gbRadioButton.Controls.Add(rbOpcjaZaplaty1);

        rbOpcjaZaplaty2 = new RadioButton
        {
            Text = "Przelew",
            Location = new System.Drawing.Point(10, 55),
            AutoSize = true
        };
        gbRadioButton.Controls.Add(rbOpcjaZaplaty2);

        rbOpcjaZaplaty3 = new RadioButton
        {
            Text = "Gotówka przy odbiorze",
            Location = new System.Drawing.Point(10, 85),
            AutoSize = true
        };
        gbRadioButton.Controls.Add(rbOpcjaZaplaty3);

        Button btnZaplacOstateczny = new Button
        {
            Text = "Zapłać",
            Location = new System.Drawing.Point(10, 115),
            Size = new System.Drawing.Size(100, 30)
        };
        btnZaplacOstateczny.Click += BtnZaplacOstateczny_Click;
        gbRadioButton.Controls.Add(btnZaplacOstateczny);
    }

    private void DodajProdukt(string nazwa, decimal cena)
    {
        ListViewItem item = new ListViewItem(nazwa);
        item.SubItems.Add($"{cena:F2} zł");
        item.Tag = cena;
        lvKoszyk.Items.Add(item);
    }

    private void BtnWybierz_Click(object? sender, EventArgs e)
    {
        WybierzProduktForm wybierzForm = new WybierzProduktForm();
        if (wybierzForm.ShowDialog() == DialogResult.OK)
        {
            if (wybierzForm.WybranyProdukt != null)
            {
                DodajProdukt(wybierzForm.WybranyProdukt, wybierzForm.WybranaCena);
                ObliczCene();
                MessageBox.Show($"Dodano {wybierzForm.WybranyProdukt} do koszyka!", "Informacja");
            }
        }
    }

    private void BtnTransport_Click(object? sender, EventArgs e)
    {
        TransportForm transportForm = new TransportForm();
        transportForm.WybraneOpcje = new List<string>(wybraneOpcjeTransportu);

        if (transportForm.ShowDialog() == DialogResult.OK)
        {
            wybraneOpcjeTransportu = transportForm.WybraneOpcje;
            if (wybraneOpcjeTransportu.Count > 0)
            {
                MessageBox.Show(
                    $"Wybrane opcje transportu:\n{string.Join("\n", wybraneOpcjeTransportu)}",
                    "Informacja");
            }
            else
            {
                MessageBox.Show("Nie wybrano żadnej opcji transportu", "Informacja");
            }
        }
    }

    private void BtnZaplac_Click(object? sender, EventArgs e)
    {
        if (lvKoszyk.Items.Count > 0)
        {
            MessageBox.Show($"Przejście do płatności. Suma: {calkowitaCena:F2} zł", "Płatność");
        }
        else
        {
            MessageBox.Show("Koszyk jest pusty!", "Uwaga");
        }
    }

    private void BtnAnuluj_Click(object? sender, EventArgs e)
    {
        lvKoszyk.Items.Clear();
        ObliczCene();
        wybraneOpcjeTransportu.Clear();
        MessageBox.Show("Koszyk został wyczyszczony!", "Informacja");
    }

    private void BtnZaplacOstateczny_Click(object? sender, EventArgs e)
    {
        if (lvKoszyk.Items.Count == 0)
        {
            MessageBox.Show("Koszyk jest pusty!", "Uwaga");
            return;
        }

        string metodaPlatnosci = rbOpcjaZaplaty1.Checked ? "Karta kredytowa" :
                                 rbOpcjaZaplaty2.Checked ? "Przelew" :
                                 "Gotówka przy odbiorze";

        string transport = wybraneOpcjeTransportu.Count > 0 
            ? string.Join(", ", wybraneOpcjeTransportu) 
            : "Brak";

        MessageBox.Show($"Zamówienie złożone!\n\n" +
                       $"Metoda płatności: {metodaPlatnosci}\n" +
                       $"Transport: {transport}\n" +
                       $"Suma: {calkowitaCena:F2} zł\n\n" +
                       $"Dziękujemy za zamówienie!",
                       "Potwierdzenie");

        lvKoszyk.Items.Clear();
        ObliczCene();
        wybraneOpcjeTransportu.Clear();
    }

    private void ObliczCene()
    {
        calkowitaCena = 0;
        foreach (ListViewItem item in lvKoszyk.Items)
        {
            calkowitaCena += (decimal)item.Tag;
        }
        lblCena.Text = $"Cena: {calkowitaCena:F2} zł";
    }
}

public class WybierzProduktForm : Form
{
    private ListView lvProdukty;
    private Button btnDodaj;
    private Button btnAnuluj;

    public string? WybranyProdukt { get; private set; }
    public decimal WybranaCena { get; private set; }

    public WybierzProduktForm()
    {
        InitializeComponent();
        DodajPrzykladoweProdukty();
    }

    private void InitializeComponent()
    {
        Text = "Lista produktów do wyboru";
        Size = new System.Drawing.Size(450, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Label lblProdukty = new Label
        {
            Text = "Lista produktów do wyboru",
            Location = new System.Drawing.Point(20, 10),
            AutoSize = true,
            Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
        };
        Controls.Add(lblProdukty);

        lvProdukty = new ListView
        {
            Location = new System.Drawing.Point(20, 35),
            Size = new System.Drawing.Size(400, 250),
            View = View.Details,
            FullRowSelect = true
        };
        lvProdukty.Columns.Add("Produkt", 280);
        lvProdukty.Columns.Add("Cena", 100);
        lvProdukty.DoubleClick += LvProdukty_DoubleClick;
        Controls.Add(lvProdukty);

        btnDodaj = new Button
        {
            Text = "Dodaj",
            Location = new System.Drawing.Point(20, 300),
            Size = new System.Drawing.Size(100, 35)
        };
        btnDodaj.Click += BtnDodaj_Click;
        Controls.Add(btnDodaj);

        btnAnuluj = new Button
        {
            Text = "Anuluj",
            Location = new System.Drawing.Point(130, 300),
            Size = new System.Drawing.Size(100, 35)
        };
        btnAnuluj.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnAnuluj);
    }

    private void DodajPrzykladoweProdukty()
    {
        DodajProdukt("Pizza Margherita", 25.00m);
        DodajProdukt("Pizza Pepperoni", 30.00m);
        DodajProdukt("Burger Classic", 20.00m);
        DodajProdukt("Sałatka Cezar", 18.00m);
        DodajProdukt("Spaghetti Carbonara", 22.00m);
        DodajProdukt("Coca-Cola", 5.00m);
        DodajProdukt("Lasagne", 28.00m);
        DodajProdukt("Sushi Set", 45.00m);
    }

    private void DodajProdukt(string nazwa, decimal cena)
    {
        ListViewItem item = new ListViewItem(nazwa);
        item.SubItems.Add($"{cena:F2} zł");
        item.Tag = cena;
        lvProdukty.Items.Add(item);
    }

    private void BtnDodaj_Click(object? sender, EventArgs e)
    {
        if (lvProdukty.SelectedItems.Count > 0)
        {
            ListViewItem wybrany = lvProdukty.SelectedItems[0];
            WybranyProdukt = wybrany.Text;
            WybranaCena = (decimal)wybrany.Tag;
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            MessageBox.Show("Wybierz produkt z listy!", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LvProdukty_DoubleClick(object? sender, EventArgs e)
    {
        if (lvProdukty.SelectedItems.Count > 0)
        {
            BtnDodaj_Click(sender, e);
        }
    }
}

public class TransportForm : Form
{
    private CheckBox chkBus;
    private CheckBox chkRower;
    private CheckBox chkHelikopter;
    private CheckBox chkSamochod;
    private CheckBox chkMotocykl;
    private CheckBox chkSkuter;
    private Button btnZapiszTransport;
    private Button btnAnuluj;

    public List<string> WybraneOpcje { get; set; } = new List<string>();

    public TransportForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Opcje transportu";
        Size = new System.Drawing.Size(350, 350);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        GroupBox gbCheckBox = new GroupBox
        {
            Text = "Wybierz opcje transportu",
            Location = new System.Drawing.Point(20, 20),
            Size = new System.Drawing.Size(300, 220)
        };
        Controls.Add(gbCheckBox);

        chkBus = new CheckBox
        {
            Text = "Bus",
            Location = new System.Drawing.Point(15, 30),
            AutoSize = true
        };
        gbCheckBox.Controls.Add(chkBus);

        chkRower = new CheckBox
        {
            Text = "Rower",
            Location = new System.Drawing.Point(15, 60),
            AutoSize = true
        };
        gbCheckBox.Controls.Add(chkRower);

        chkHelikopter = new CheckBox
        {
            Text = "Helikopter",
            Location = new System.Drawing.Point(15, 90),
            AutoSize = true
        };
        gbCheckBox.Controls.Add(chkHelikopter);

        chkSamochod = new CheckBox
        {
            Text = "Samochód",
            Location = new System.Drawing.Point(15, 120),
            AutoSize = true
        };
        gbCheckBox.Controls.Add(chkSamochod);

        chkMotocykl = new CheckBox
        {
            Text = "Motocykl",
            Location = new System.Drawing.Point(15, 150),
            AutoSize = true
        };
        gbCheckBox.Controls.Add(chkMotocykl);

        chkSkuter = new CheckBox
        {
            Text = "Skuter",
            Location = new System.Drawing.Point(15, 180),
            AutoSize = true
        };
        gbCheckBox.Controls.Add(chkSkuter);

        btnZapiszTransport = new Button
        {
            Text = "Zapisz",
            Location = new System.Drawing.Point(20, 260),
            Size = new System.Drawing.Size(100, 35)
        };
        btnZapiszTransport.Click += BtnZapiszTransport_Click;
        Controls.Add(btnZapiszTransport);

        btnAnuluj = new Button
        {
            Text = "Anuluj",
            Location = new System.Drawing.Point(130, 260),
            Size = new System.Drawing.Size(100, 35)
        };
        btnAnuluj.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnAnuluj);
    }

    private void BtnZapiszTransport_Click(object? sender, EventArgs e)
    {
        WybraneOpcje.Clear();

        if (chkBus.Checked) WybraneOpcje.Add("Bus");
        if (chkRower.Checked) WybraneOpcje.Add("Rower");
        if (chkHelikopter.Checked) WybraneOpcje.Add("Helikopter");
        if (chkSamochod.Checked) WybraneOpcje.Add("Samochód");
        if (chkMotocykl.Checked) WybraneOpcje.Add("Motocykl");
        if (chkSkuter.Checked) WybraneOpcje.Add("Skuter");

        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        chkBus.Checked = WybraneOpcje.Contains("Bus");
        chkRower.Checked = WybraneOpcje.Contains("Rower");
        chkHelikopter.Checked = WybraneOpcje.Contains("Helikopter");
        chkSamochod.Checked = WybraneOpcje.Contains("Samochód");
        chkMotocykl.Checked = WybraneOpcje.Contains("Motocykl");
        chkSkuter.Checked = WybraneOpcje.Contains("Skuter");
    }
}
