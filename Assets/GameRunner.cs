using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameRunner : MonoBehaviour
{
    private List<string> gospelCatchphrases = new List<string>
{
    // Extra inserts
    "Aaronic Priesthood", "Melchizedek Priesthood", "Laying on of hands", "Restoration", "First Vision",
    "Plan of Salvation", "Exaltation", "Celestial marriage", "Eternal progression", "Second Coming",

    // Christlike Attributes
    "Charity", "Humility", "Meekness", "Patience", "Kindness", "Forgiveness", "Love",
    "Service", "Gratitude", "Integrity", "Faithfulness", "Obedience", "Diligence", "Hope", "Joy",
    "Light", "Longsuffering", "Compassion", "Self-control",

    // Gospel Principles
    "Faith", "Repentance", "Baptism", "Holy Ghost", "Endure to the end",
    "Obedience", "Prayer", "Revelation", "Grace", "Atonement",
    "Forgiveness", "Eternal life", "Agency", "Resurrection", "Charity",
    "Hope", "Love", "Covenants", "Sacrifice", "Tithing",

    // Scriptures
    "Book of Mormon", "Doctrine and Covenants", "Pearl of Great Price", "Old Testament", "New Testament",
    "Moroni", "Nephi", "Alma", "Mosiah", "Ether",
    "Enos", "Isaiah", "Joseph Smith—History", "Articles of Faith", "King Benjamin",
    "Ammon", "Stripling Warriors", "Liahona", "Plates of Brass", "Tree of Life",

    // People
    "Joseph Smith", "Emma Smith", "Brigham Young", "Russell M. Nelson",
    "Moses", "Adam", "John the Baptist", "Angel Moroni", "Lehi", "Sariah",
    "Abinadi", "Helaman", "Samuel the Lamanite", "Captain Moroni", "Jared",
    "The Brother of Jared", "Mormon", "Jesus Christ", "Heavenly Father", "Adam and Eve",

    // Ordinances
    "Baptism by Immersion", "Confirmation", "Priesthood Ordination", "Sacrament", "Endowment",
    "Sealing", "Anointing", "Blessing the Sick", "Baby blessing",

    // Places
    "Salt Lake City", "Nauvoo", "Palmyra", "Kirtland", "Missouri",
    "Sacred Grove", "Hill Cumorah", "Zion", "Temple Square",


    // local
    "Durham 2nd Ward", "Durham 5th Ward",
    "Bishop Schmutz", "Kymastrie", 
    
    // Church Organization
    "Prophet", "Apostles", "First Presidency", "Quorum of the Twelve", "Stake President",
    "Bishop", "Relief Society", "Young Women", "Primary", "Elders Quorum",
    "Deacons", "Teachers", "Priests", "Missionaries", "Ward",
    "Stake", "General Conference", "Sunday School", "Seminary", "Institute",

    // Missionary Terms
    "Mission call", "Name tag", "Preach My Gospel", "Transfer", "Companion",
    "Zone", "District", "Area book", "Tracting", "White handbook",

    // Values / Youth Themes
    "Divine nature", "Individual worth", "Good works", "Integrity", "Knowledge",
    "Choice and accountability", "Virtue", "Faith in every footstep", "Strength of Youth", "Stand in holy places",

    // Temples
    "Recommend", "Sealing power", "Baptistry", "Garments",
    "Family history", "Genealogy", "Temple work", "Spirit of Elijah", "Endowment session",

    // Miscellaneous
    "Sabbath day", "Fasting", "Testimony", "Patriarchal blessing", "Scriptures",
    "Plan of Salvation", "Pre-earth life", "Spirit world", "Celestial kingdom", "Telestial kingdom",
    "Terrestrial kingdom", "Judgment", "War in Heaven", "Eternal families", "Church Handbook",
    "Modesty", "Word of Wisdom", "Law of Chastity", "Family Home Evening", "Come, Follow Me",

    // Events / Holidays
    "Pioneer Day", "Easter", "Christmas", "Trek",
    "Youth conference", "Girls camp", "8 Years Old", "Seminary graduation",

    // Church Media / Culture
    "The Friend", "Liahona", "Saints", "FSY", "Music and the Spoken Word",
    "The Tabernacle Choir at Temple Square", "I Am a Child of God", "Families Can Be Together Forever", "Called to Serve", "Book of Mormon Stories",

    // Doctrinal Phrases
    "I will go and do", "Choose the right", "Be ye therefore perfect", "Press forward", "Follow the prophet",
    "Faith without works", "Peace in Christ", "Keep the commandments", "Small and simple things", "Endure to the end",

    // Jesus multiple times with multiple namesfor emphasis
    "Jesus Christ", "Savior", "Redeemer", "Messiah",
    "Lord", "Master", "Son of God", "Alpha and Omega", "Light of the World",
    "Prince of Peace", "Good Shepherd", "Lamb of God", "Bread of Life", "Living Water",
    "Jesus", "Christ"
};



    [SerializeField] private TextMeshProUGUI word;
    private int currentIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        gospelCatchphrases.Shuffle();
        PickNextWord();
        currentIndex = 0;
    }

    public void PickNextWord()
    {
        word.text = gospelCatchphrases[currentIndex];
        currentIndex++;
        if (currentIndex >= gospelCatchphrases.Count)
        {
            gospelCatchphrases.Shuffle(); // Shuffle the list again when we reach the end
            currentIndex = 0;
        }
    }
}

public static class ListExtensions
{
    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1); // Use Unity's Random.Range
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}
