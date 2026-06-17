// ==========================================
// १. मुख्य प्रोसेस (यहाँ मेनुको लिस्ट र टेबल कल गरिएको छ)
// ==========================================
Menu[] menus = new Menu[] {
    new MainMenu("黒毛和牛ステーキ", "ジューシーで柔らかなステーキです。", 3000, false),
    new MainMenu("ベジタブルカレー", "野菜をたっぷりと使った、スパイシーなカレーです。", 2400, true),
    new DrinkMenu("メロンソーダ", "爽やかな甘さが楽しめるメロンソーダです。", 400, true),
    new DrinkMenu("ホットコーヒー", "丁寧に焙煎されたコーヒー豆を使用しています。", 500, false),
};

// HTML टेबल जेनेरेट गरेर कन्सोलमा देखाउने
string tableHtml = GenerateTable(menus);
Console.WriteLine(tableHtml);


// ==========================================
// २. टेबल जेनेरेट गर्ने मेथड (public हटाएर menus पास गरिएको छ)
// ==========================================
string GenerateTable(Menu[] menus)
{
    string table = "<table border='1'>\n";
    table += "<tr><th>メニュー名</th><th>価格(税込み)</th><th>説明</th><th>補足</th></tr>\n";

    foreach (Menu menu in menus)
    {
        table += "<tr>";
        table += $"<td>{menu.Name}</td>";
        table += $"<td>{menu.GetPriceWithTax()}円</td>";
        table += $"<td>{menu.Description}</td>";

        string note;
        if (menu is DrinkMenu) //★(a1) is演算子による型判別
        {
            DrinkMenu drinkMenu = (DrinkMenu)menu; //★(b1) 型キャスト
            note = drinkMenu.IsCold ? "（冷）" : "";
        }
        else if (menu is MainMenu) //★(a2) is演算子による型判別
        {
            MainMenu mainMenu = (MainMenu)menu; //★(b2) 型キャスト
            note = mainMenu.IsVegetarian ? "（菜食）" : "";
        }
        else
        {
            note = "";
        }

        table += $"<td>{note}</td>";
        table += "</tr>\n";
    }

    table += "</table>";
    return table;
}


// ==========================================
// ३. क्लासका परिभाषाहरू (इन्हेरिटेन्स संरचना)
// ==========================================
abstract class Menu
{
    private string name;
    private string description;
    private int price;

    public Menu(string name, string description, int price)
    {
        this.name = name;
        this.description = description;
        this.price = price;
    }

    public string Name => name;
    public string Description => description;
    public int Price => price;

    public int GetPriceWithTax()
    {
        const double taxRate = 0.1; // उपभोक्ता कर १०%
        return (int)Math.Round(price * (1 + taxRate));
    }
}

class DrinkMenu : Menu
{
    private bool isCold;

    public DrinkMenu(string name, string description, int price, bool isCold)
        : base(name, description, price)
    {
        this.isCold = isCold;
    }

    public bool IsCold => isCold;
}

class MainMenu : Menu
{
    private bool isVegetarian;

    public MainMenu(string name, string description, int price, bool isVegetarian)
        : base(name, description, price)
    {
        this.isVegetarian = isVegetarian;
    }

    public bool IsVegetarian => isVegetarian;
}