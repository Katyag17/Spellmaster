using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WordManager : MonoBehaviour
{
    private List<char> currentWord = new List<char>();
    private HashSet<string> wordList = new HashSet<string>();
    public TextMeshProUGUI displayText;
    public TextMeshProUGUI resultText;
    private List<Letter> allLetters = new List<Letter>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        LoadWordList();
    }

    public void RegisterLetter(Letter letter)
    {
        allLetters.Add(letter);
    }
    public void AddLetter(char letter)
    {
        currentWord.Add(letter);
        Debug.Log("Current Word: " + GetWord());
        UpdateDisplayText();
    }

    public List<Letter> GetAllLetters()
    {
        return allLetters;
    }
    private string GetWord()
    {
        return new string(currentWord.ToArray());
    }

    private void UpdateDisplayText()
    {
        if (displayText == null)
    {
        Debug.LogError("Display Text is NULL! Make sure it is assigned in the Inspector.");
        return;
    }
        displayText.text = GetWord();
    }
    public void SubmitWord()
    {
        string word = GetWord();
        if (resultText == null)
        {
            Debug.LogError("Result Text is null");
        }
        if (wordList.Contains(word))
        {
            resultText.text = "<color=green>Slayed!</color>";
            Debug.Log("Valid Word: " + word);
        }
        else
        {
            resultText.text = "<color=red>Wrong spell!</color>";
            Debug.Log("Invalid Word: " + word);
        }
    }

    //Replace with a real word database later
    private void LoadWordList()
    {
        string[] words = {"APPLE", "BAKER", "CANDLE", "DANCE", "EAGER", "FEAST", 
        "GLIDE", "HAMMER", "ICICLE", "JOLLY", "KITTEN", "LIVELY", "MIRTH", "NOBLE", 
        "ORANGE", "PUZZLE", "QUILT", "RIDER", "SIGNAL", "TIMID", "URGENT", "VELVET", 
        "WHISK", "XENON", "YELLOW", "ZEBRA", "ARROW", "BREEZE", "CRISP", "DARING", 
        "ECLIPSE", "FUMBLE", "GLISTEN", "HONEST", "INLET", "JUMPER", "KNEEL", "LOCKET", 
        "MELLOW", "NUZZLE", "ORBIT", "PLUSH", "QUIRK", "RIPPLE", "SNEEZE", "TANGLE", 
        "UPLIFT", "VORTEX", "WANDER", "XYLOSE", "YEARN", "ZIPPER", "ADMIRE", "BUBBLE", 
        "CHARGE", "DRIFT", "EMBER", "FLICK", "GLANCE", "HASTEN", "IMPACT", "JUGGLE", 
        "KINDLY", "LINGER", "MUDDLE", "NOTICE", "OPINE", "PRANCE", "QUIVER", "RESCUE", 
        "SHIVER", "TACKLE", "UPRISE", "VANISH", "WOBBLE", "X-RAY", "YONDER", "ZINGER", 
        "BAFFLE", "CACKLE", "DABBLE", "ENDEAR", "FLINCH", "GROUSE", "HUMBLE", "INVENT", 
        "JOVIAL", "KNOTTY", "LUMBER", "MINGLE", "NARROW", "OYSTER", "PONDER", "QUAINT", 
        "RUSTIC", "SNAPPY", "THRIFT", "VIBRANT", "WICKED", "XENIAL", "YAMMER", "ZEPHYR", 
        "BLUSH", "CRISP", "DIZZY", "ELATE", "FROST", "GLORY", "HATCH", "IVORY", "JOLLY", 
        "KEEN", "LUCKY", "MIRTH", "NIFTY", "OPAL", "PEARLY", "QUIRK", "RAPID", "SLICK", 
        "TONIC", "UNITY", "VIVID", "WITTY", "XYLO", "YOUNG", "ZESTY", "ACE", "ACT", 
        "AGE", "AIM", "AIR", "ANT", "ARC", "ARM", "ART", "ASK", "BAD", "BAG", "BAN", 
        "BAR", "BAT", "BAY", "BED", "BEE", "BEG", "BIG", "BIN", "BIT", "BOG", "BOX", 
        "BUN", "BUS", "BUY", "CAB", "CAN", "CAR", "CAT", "COD", "COT", "COW", "CUT", 
        "DAB", "DAD", "DAM", "DAY", "DEN", "DEW", "DIG", "DIM", "DIN", "DIP", "DOG", 
        "DOT", "DRY", "DUB", "DUG", "EAT", "EEL", "EGG", "EGO", "ELF", "END", "ERA", 
        "EVE", "EYE", "FAN", "FAR", "FAT", "FIX", "FLY", "FOE", "FOG", "FUN", "FUR", 
        "GAG", "GAP", "GAS", "GEM", "GIG", "GOD", "GOT", "GUN", "GUT", "HAG", "HAM", 
        "HAT", "HAY", "HEM", "HEN", "HIP", "HIT", "HOT", "HUG", "HUT", "ICE", "ILL", 
        "INK", "INN", "JAM", "JAR", "JAW", "JET", "JIG", "JOB", "JOG", "JOY", "JUG", 
        "KEY", "KID", "KIN", "KIT", "LAB", "LAD", "LAG", "LAM", "LAP", "LAY", "LEG", 
        "LET", "LID", "LOG", "LOT", "LOW", "MAD", "MAN", "MAP", "MAT", "MEN", "MET", 
        "MIX", "MOB", "MOM", "MOP", "MUD", "NAP", "NET", "NOD", "NUN", "OAK", "OAR", 
        "OIL", "OLD", "ONE", "OWL", "PAD", "PAN", "PAR", "PAT", "PAW", "PEA", "PET", 
        "PIN", "PIT", "POD", "POP", "POT", "PRO", "PUP", "PUT", "RAG", "RAM", "RAN", 
        "RAP", "RAT", "RAW", "RED", "RIB", "RID", "RIM", "RIP", "ROD", "ROT", "ROW", 
        "RUG", "RUN", "SAD", "SAP", "SAT", "SAW", "SEA", "SET", "SIP", "SIT", "SKY", 
        "SON", "SOP", "SOW", "SUN", "TAB", "TAG", "TAN", "TAP", "TAR", "TAX", "TEA", 
        "TIE", "TIP", "TOE", "TOP", "TUB", "TUG", "URN", "USE", "VAN", "VAT", "VET", 
        "VIA", "VIE", "WAG", "WAR", "WAY", "WEB", "WED", "WET", "WIG", "WIN", "WIT",
        "WIN", "YAK", "YAM", "YAP", "YAW", "YET", "YUM", "ZAP", "ZIG", "ZIP", "ZIT",
        "ABLE", "ACID", "ACME", "AIDE", "AIM", "ALSO", "AMIR", "ANAL", "ARID", "ARMY", 
        "BARK", "BASE", "BATH", "BILL", "BIND", "BLOW", "BOLD", "BONE", "BOTH", "CAGE", 
        "CAMP", "CANE", "CLAD", "COAL", "COIN", "COLD", "CORE", "DAMP", "DASH", "DICE", 
        "DINE", "DIRT", "DISC", "DOVE", "EASY", "EDGE", "EGO", "EXIT", "FAIR", "FALL", 
        "FINE", "FLUX", "FOAM", "FORM", "FURY", "GATE", "GLOW", "GONE", "GOOD", "GORE", 
        "HACK", "HALO", "HANK", "HARM", "HATE", "HEAL", "HEFT", "HONE", "HURT", "IRON", 
        "JOLT", "JUMP", "KISS", "KNOT", "KNIT", "LACE", "LAMP", "LARK", "LATE", "LEAD", 
        "LIME", "MARCH", "MATE", "MELT", "MICE", "MILD", "MINE", "NEAR", "NEED", "NICE",
        "NOON", "PAST", "PAVE", "PILL", "PINK", "PLOT", "PORT", "QUAD", "RACE", "RANK",
        "RAVE", "ROAD", "ROSE", "RUSH", "SAFE", "SINK", "SLED", "SNAP", "SOLE", "SORE", 
        "SOUR", "STOP", "SUE", "SURE", "TACK", "TALL", "TAME", "TAPE", "TIER", "TIES", 
        "TIME", "TURN", "VILE", "VOLT", "VOTE", "WAGE", "WALK", "WARM", "WEAR", 
        "WEST", "WICK", "WILT", "YARD", "YEAR", "YELL", "YOGA"};
        foreach (string word in  words)
        {
            wordList.Add(word);
        }

    }

    public void ResetWord()
    {
        currentWord.Clear();
        resultText.text = "";
        UpdateDisplayText();
        Debug.Log("Word Reset");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
