using System.Collections.Generic;
using System.Linq;

namespace StrandBerry
{
    /// <summary>All words on the screen, English first and Greek second. {0} and {1} are filled in by the caller.</summary>
    public static class Texts
    {
        public static bool Greek;

        static readonly string[] en = { "Pineapple", "Strawberry", "Lime", "Blueberry", "Orange", "Grape", "Peach", "Coconut" };
        // Plain, then with the article as subject, object and owner.
        static readonly string[,] el =
        {
            { "Ανανάς", "Ο Ανανάς", "τον Ανανά", "του Ανανά" }, { "Φράουλα", "Η Φράουλα", "τη Φράουλα", "της Φράουλας" },
            { "Λάιμ", "Το Λάιμ", "το Λάιμ", "του Λάιμ" }, { "Μύρτιλο", "Το Μύρτιλο", "το Μύρτιλο", "του Μύρτιλου" },
            { "Πορτοκάλι", "Το Πορτοκάλι", "το Πορτοκάλι", "του Πορτοκαλιού" }, { "Σταφύλι", "Το Σταφύλι", "το Σταφύλι", "του Σταφυλιού" },
            { "Ροδάκινο", "Το Ροδάκινο", "το Ροδάκινο", "του Ροδάκινου" }, { "Καρύδα", "Η Καρύδα", "την Καρύδα", "της Καρύδας" }
        };

        /// <summary>The name alone, as on a button.</summary>
        public static string Name(int fruit) { return Greek ? el[fruit, 0] : en[fruit]; }
        /// <summary>The fruit does something.</summary>
        public static string Who(int fruit) { return Greek ? el[fruit, 1] : en[fruit]; }
        /// <summary>Something happens to the fruit.</summary>
        public static string Whom(int fruit) { return Greek ? el[fruit, 2] : en[fruit]; }
        /// <summary>Something belongs to the fruit.</summary>
        public static string Whose(int fruit) { return Greek ? el[fruit, 3] : en[fruit] + "'s"; }

        public static string List(IEnumerable<string> words)
        {
            var a = words.ToList();
            return a.Count < 2 ? string.Concat(a) : string.Join(", ", a.Take(a.Count - 1)) + (Greek ? " και " : " and ") + a[a.Count - 1];
        }

        public static string Get(string key, params object[] args)
        {
            var t = words[key][Greek ? 1 : 0];
            return args.Length == 0 ? t : string.Format(t, args);
        }

        /// <summary>Picks key1 for one and key2 for any other number.</summary>
        public static string Count(string key, int n) { return Get(key + (n == 1 ? "1" : "2"), n); }

        public static string Item(Item k) { return Get("item." + k); }
        /// <summary>For the middle of a sentence.</summary>
        public static string Lower(Item k) { var t = Item(k); return k == StrandBerry.Item.Keys ? t : char.ToLower(t[0]) + t.Substring(1); }

        public static string Bag(IEnumerable<Item> bag)
        {
            var parts = bag.GroupBy(k => k).Select(g => g.Key == StrandBerry.Item.Food || g.Key == StrandBerry.Item.Water ? g.Count() + " " + Get("the." + g.Key)
                : (g.Count() > 1 ? g.Count() + " x " : "") + Lower(g.Key)).ToList();
            return parts.Count == 0 ? Get("nothing") : string.Join(", ", parts);
        }

        static readonly Dictionary<string, string[]> words = new Dictionary<string, string[]>
        {
            // Home
            { "pick", new[] { "Tap your fruit in seating order", "Διαλέξτε φρούτα με τη σειρά που κάθεστε" } },
            { "timerOn", new[] { "Timer {0} s", "{0} δευτ." } }, { "timerOff", new[] { "Timer off", "Χωρίς χρόνο" } },
            { "soundOn", new[] { "Sound on", "Ήχος" } }, { "soundOff", new[] { "Sound off", "Σίγαση" } },
            { "rules", new[] { "Rules", "Κανόνες" } }, { "language", new[] { "Ελληνικά", "English" } },
            { "few", new[] { "Pick at least 4 fruits", "Τουλάχιστον 4 φρούτα" } }, { "start", new[] { "Start with {0} players", "Πάμε, {0} παίκτες" } },
            { "bots", new[] { "Practice alone with {0} bots", "Εξάσκηση με {0} μποτ" } }, { "resume", new[] { "Continue the game, day {0}", "Συνέχεια, μέρα {0}" } },
            { "back", new[] { "Back", "Πίσω" } }, { "next", new[] { "Next", "Επόμενο" } },

            // Heads-up display
            { "food", new[] { "food", "φαγητό" } }, { "water", new[] { "water", "νερό" } }, { "the.Food", new[] { "food", "φαγητό" } }, { "the.Water", new[] { "water", "νερό" } },
            { "fits", new[] { "Raft fits {0} of {1}", "Χωράει {0} από {1}" } },
            { "seatsOf", new[] { "{0} of {1}", "{0} στις {1}" } }, { "seats", new[] { "raft seats", "θέσεις" } }, { "day", new[] { "Day {0}", "Μέρα {0}" } },
            { "stormTonight", new[] { "Storm tonight", "Απόψε!" } }, { "stormFrom", new[] { "Storm from {0}", "Μπόρα από {0}" } }, { "stormNear", new[] { "Storm is close", "Έρχεται μπόρα" } },

            // Passing the phone
            { "rain", new[] { "Rain today: {0} water per trip", "Βροχή σήμερα: {0} νερό ανά διαδρομή" } },
            { "lastDay", new[] { "Last day. The raft leaves tonight.", "Τελευταία μέρα. Η σχεδία φεύγει απόψε." } },
            { "yourTurn", new[] { "Your turn", "Σειρά σου" } }, { "passTo", new[] { "Pass to", "Δώσε το κινητό" } },
            { "hold", new[] { "Hold to open", "Κράτα πατημένο" } }, { "holding", new[] { "Keep holding", "Κράτα λίγο ακόμα" } },
            { "quit", new[] { "End game", "Τέλος παιχνιδιού" } }, { "quitSure", new[] { "Tap again to end the game", "Πάτα ξανά για τέλος" } },

            // A turn
            { "what", new[] { "What do you do today, {0}?", "Τι κάνεις σήμερα, {0};" } },
            { "fish", new[] { "Fish", "Ψάρεμα" } }, { "fishInfo", new[] { "1 to 4 food", "1 έως 4 φαγητό" } }, { "waterJob", new[] { "Water", "Νερό" } }, { "waterInfo", new[] { "{0} water today", "{0} νερό σήμερα" } },
            { "wood", new[] { "Wood", "Ξύλα" } }, { "woodInfo", new[] { "Next seat needs {0}", "Επόμενη θέση: {0}" } }, { "wreck", new[] { "Wreck", "Ναυάγιο" } }, { "wreckInfo", new[] { "1 secret item", "1 κρυφό πράγμα" } },
            { "steal", new[] { "Steal the raft", "Κλέψε τη σχεδία" } }, { "stealInfo", new[] { "Works if exactly {0} of you try it tonight", "Πετυχαίνει αν το κάνετε ακριβώς {0} απόψε" } },
            { "trade", new[] { "Trade a sealed box", "Αντάλλαξε κλειστό κουτί" } }, { "bag", new[] { "Your secret bag", "Η κρυφή σου τσάντα" } },
            { "hiddenFood", new[] { "{0} hidden food", "{0} κρυφό φαγητό" } }, { "hiddenWater", new[] { "{0} hidden water", "{0} κρυφό νερό" } },
            { "give", new[] { "Give 1", "Δώσε 1" } }, { "use", new[] { "Use", "Χρήση" } }, { "aim", new[] { "Aim", "Στόχος" } },
            { "gave", new[] { "1 {0} goes to the camp. Nobody knows it was you.", "1 {0} πάει στην κατασκήνωση. Κανείς δεν ξέρει ότι ήσουν εσύ." } },
            { "aimAt", new[] { "{0}: who gets it?", "{0}: σε ποιον;" } }, { "tradeWith", new[] { "Trade with whom?", "Με ποιον ανταλλάσσεις;" } },

            // What an item did
            { "did.Planks", new[] { "Planks are on the raft.", "Οι σανίδες μπήκαν στη σχεδία." } },
            { "did.Baro0", new[] { "The storm is tonight.", "Η μπόρα έρχεται απόψε." } }, { "did.Baro1", new[] { "The storm lands in {0} day.", "Η μπόρα έρχεται σε {0} μέρα." } }, { "did.Baro2", new[] { "The storm lands in {0} days.", "Η μπόρα έρχεται σε {0} μέρες." } },
            { "did.Crab", new[] { "{0} misses tomorrow.", "{0} χάνει την αυριανή μέρα." } }, { "did.Spy", new[] { "In {0} bag: {1}.", "Στην τσάντα {0}: {1}." } },
            { "did.Hook", new[] { "You stole {0}.", "Έκλεψες: {0}." } }, { "did.Hook0", new[] { "{0} bag was empty.", "Άδεια η τσάντα {0}." } },
            { "did.Gun", new[] { "{0} bag is yours: {1}.", "Η τσάντα {0} είναι δική σου: {1}." } }, { "did.GunPan", new[] { "The bullet bounced off a frying pan.", "Η σφαίρα χτύπησε σε τηγάνι." } },

            // Results of a job
            { "waitRaft", new[] { "You wait by the raft", "Περιμένεις δίπλα στη σχεδία" } }, { "waitInfo", new[] { "It needs exactly {0} thieves tonight. Otherwise the camp learns your name.", "Χρειάζονται ακριβώς {0} κλέφτες απόψε. Αλλιώς όλοι μαθαίνουν το όνομά σου." } },
            { "goBack", new[] { "Go back", "Άλλαξα γνώμη" } }, { "doIt", new[] { "Do it", "Το κάνω" } }, { "toBag", new[] { "Put it in your bag", "Στην τσάντα" } },
            { "bite", new[] { "Snake bite", "Σε δάγκωσε φίδι" } }, { "biteInfo", new[] { "You drop all but 1 wood and miss tomorrow.", "Κρατάς μόνο 1 ξύλο και χάνεις την αυριανή μέρα." } }, { "limp", new[] { "Limp back", "Γύρνα κουτσαίνοντας" } },
            { "logs1", new[] { "{0} log", "{0} ξύλο" } }, { "logs2", new[] { "{0} logs", "{0} ξύλα" } }, { "logRisk", new[] { "One more log carries a 1 in {0} chance of a snake.", "Ένα ακόμα ξύλο: 1 στις {0} πιθανότητες για φίδι." } }, { "logFull", new[] { "That is all you can carry.", "Δεν σηκώνεις άλλο." } },
            { "more", new[] { "One more", "Ένα ακόμα" } }, { "takeBack", new[] { "Take {0} back", "Φέρε {0} πίσω" } },
            { "gotFood", new[] { "You got {0} food", "Βρήκες {0} φαγητό" } }, { "gotWater", new[] { "You got {0} water", "Βρήκες {0} νερό" } }, { "gotInfo", new[] { "The camp only sees the total.", "Οι άλλοι βλέπουν μόνο το σύνολο." } },
            { "hide", new[] { "Hide 1, give {0}", "Κρύψε 1, δώσε {0}" } }, { "giveAll", new[] { "Give all {0}", "Δώσε και τα {0}" } }, { "giveIt", new[] { "Give it", "Δώσ' το" } },

            // Trade
            { "box", new[] { "What goes in the box?", "Τι βάζεις στο κουτί;" } }, { "boxInfo", new[] { "Say out loud what is in it. You may lie.", "Πες δυνατά τι έχει μέσα. Μπορείς να πεις ψέματα." } }, { "empty", new[] { "Nothing. Send it empty.", "Τίποτα. Στείλ' το άδειο." } },
            { "offer", new[] { "{0} offers you a sealed box", "{0} σου δίνει ένα κλειστό κουτί" } }, { "offerInfo", new[] { "Ask what is in it. Then fill your own box, or say no.", "Ρώτα τι έχει μέσα. Μετά γέμισε το δικό σου κουτί ή πες όχι." } }, { "refuse", new[] { "No trade", "Δεν ανταλλάσσω" } },
            { "opened", new[] { "In the box: {0}", "Στο κουτί: {0}" } }, { "openedNone", new[] { "The box is empty", "Το κουτί είναι άδειο" } }, { "openedInfo", new[] { "Keep a straight face.", "Μη δείξεις τίποτα." } }, { "refused", new[] { "{0} said no.", "{0} είπε όχι." } },

            // Shots
            { "bang", new[] { "BANG!", "ΜΠΑΜ!" } }, { "jam", new[] { "{0} is jam", "{0} έγινε μαρμελάδα" } }, { "jamInfo", new[] { "{0} pulled the trigger and took the bag.", "{0} πάτησε τη σκανδάλη και πήρε την τσάντα." } },
            { "clang", new[] { "CLANG!", "ΝΤΑΝΓΚ!" } }, { "pan", new[] { "{0} had a frying pan", "{0} είχε τηγάνι" } }, { "panInfo", new[] { "{0} fired. The pan took the bullet.", "{0} πυροβόλησε. Το τηγάνι σταμάτησε τη σφαίρα." } },

            // Night
            { "night", new[] { "Night {0}", "Νύχτα {0}" } }, { "stormHere", new[] { "The storm is here", "Η μπόρα έφτασε" } },
            { "r.shot", new[] { "{0} shot {1}.", "{0} πυροβόλησε {1}." } }, { "r.few", new[] { "{0} tried to steal the raft. It needed {1} thieves.", "Απόπειρα κλοπής: {0}. Χρειάζονταν {1} κλέφτες." } }, { "r.many", new[] { "{0} all jumped on {1} seats. The raft lost a seat.", "Απόπειρα κλοπής: {0}, για {1} θέσεις. Η σχεδία έχασε μία θέση." } },
            { "r.fish", new[] { "{0} went fishing. {1} food came back.", "Για ψάρεμα πήγαν: {0}. Έφεραν {1} φαγητό." } }, { "r.water", new[] { "{0} went for water at {2} each. {1} came back.", "Για νερό ({2} ο καθένας) πήγαν: {0}. Έφεραν {1}." } }, { "r.wood", new[] { "{0} went for wood. {1} came back.", "Για ξύλα πήγαν: {0}. Έφεραν {1}." } },
            { "r.wreck", new[] { "{0} searched the wreck and said nothing.", "Στο ναυάγιο έψαξαν: {0}. Δεν είπαν τίποτα." } }, { "r.bitten", new[] { "Snake bite: {0}. No turn tomorrow.", "Δάγκωμα φιδιού: {0}. Αύριο δεν παίζουν." } }, { "r.crab", new[] { "Someone put a crab in bed with: {0}.", "Κάποιος έβαλε καβούρι στο κρεβάτι: {0}." } },
            { "Water", new[] { "Water", "Νερό" } }, { "Food", new[] { "Food", "Φαγητό" } }, { "short", new[] { "{0} short", "λείπουν {0}" } }, { "for", new[] { "{0} for {1}", "{0} για {1}" } },
            { "seatInfo1", new[] { "{0} seat for {1}. Each place also takes 1 food and 1 water.", "{0} θέση για {1}. Κάθε θέση θέλει και 1 φαγητό και 1 νερό." } }, { "seatInfo2", new[] { "{0} seats for {1}. Each place also takes 1 food and 1 water.", "{0} θέσεις για {1}. Κάθε θέση θέλει και 1 φαγητό και 1 νερό." } },
            { "run", new[] { "Run for the raft", "Όλοι στη σχεδία" } }, { "noWater", new[] { "Not enough water", "Δεν φτάνει το νερό" } }, { "noFood", new[] { "Not enough food", "Δεν φτάνει το φαγητό" } }, { "sleep", new[] { "Eat, drink, sleep", "Φαΐ, νερό, ύπνος" } },

            // Vote
            { "v.Water", new[] { "Who becomes juice?", "Ποιος θα γίνει χυμός;" } }, { "v.Food", new[] { "Who becomes fruit salad?", "Ποιος θα γίνει φρουτοσαλάτα;" } }, { "v.Raft", new[] { "Who stays on the beach?", "Ποιος μένει στην παραλία;" } },
            { "middle", new[] { "Phone in the middle. Everyone points, dead fruits too.", "Το κινητό στη μέση. Δείχνουν όλοι, και οι φαγωμένοι." } }, { "point", new[] { "Point!", "Δείξτε!" } },
            { "tapYours", new[] { "Tap the fruit you point at.", "Πάτα το φρούτο που δείχνεις." } }, { "tapMost", new[] { "Tap the fruit with the most fingers.", "Πατήστε το φρούτο με τα περισσότερα δάχτυλα." } },
            { "bat", new[] { "The bat counts twice: {0}.", "Το ρόπαλο μετράει διπλά: {0}." } }, { "tied", new[] { "Tied? {0} decides.", "Ισοπαλία; Αποφασίζει: {0}." } }, { "coin", new[] { "Flip a coin", "Κορώνα ή γράμματα" } },
            { "raftHas", new[] { "{0} seats, {1} food, {2} water, {3} fruits.", "Θέσεις {0}, φαγητό {1}, νερό {2}, φρούτα {3}." } }, { "fingers", new[] { "{0} of {1} fingers", "{0} από τα {1} δάχτυλα" } },

            // Verdict
            { "x.Juice", new[] { "{0} is juice", "{0} έγινε χυμός" } }, { "x.JuiceInfo", new[] { "Everyone else drinks tonight.", "Οι άλλοι πίνουν απόψε." } }, { "x.Salad", new[] { "{0} is fruit salad", "{0} έγινε φρουτοσαλάτα" } }, { "x.SaladInfo", new[] { "Everyone else eats tonight.", "Οι άλλοι τρώνε απόψε." } }, { "inBag", new[] { "In the bag: {0}.", "Στην τσάντα: {0}." } },
            { "x.SavedFood", new[] { "{0} had food hidden", "{0} είχε κρυφό φαγητό" } }, { "x.SavedWater", new[] { "{0} had water hidden", "{0} είχε κρυφό νερό" } }, { "x.SavedInfo", new[] { "Safe for tonight. Point again.", "Γλίτωσε για απόψε. Δείξτε ξανά." } }, { "x.SavedAll", new[] { "Everyone had their own. Nobody gets eaten.", "Όλοι είχαν κρύψει κάτι. Δεν τρώγεται κανείς." } },
            { "x.Left", new[] { "{0} stays on the beach", "{0} μένει στην παραλία" } }, { "x.Floated", new[] { "{0} had a life jacket", "{0} είχε σωσίβιο" } }, { "x.FloatedInfo", new[] { "And floats home anyway.", "Γυρίζει σπίτι κολυμπώντας." } },

            // End
            { "e.All", new[] { "Everyone left alive sails home", "Όσοι έζησαν γυρίζουν σπίτι" } }, { "e.Stolen", new[] { "The raft was stolen", "Έκλεψαν τη σχεδία" } }, { "e.Storm", new[] { "{0} of {1} got off the island", "Σώθηκαν {0} από τους {1}" } }, { "e.Nobody", new[] { "Nobody got off the island", "Δεν σώθηκε κανείς" } },
            { "truth", new[] { "What really happened", "Τι έγινε στ' αλήθεια" } }, { "straight", new[] { "Played it straight.", "Έπαιξε τίμια." } }, { "secretly", new[] { "Secretly: {0}.", "Στα κρυφά: {0}." } }, { "kept", new[] { "Kept: {0}.", "Κράτησε: {0}." } },
            { "f.None", new[] { "Was left behind.", "Έμεινε πίσω." } }, { "f.Juice", new[] { "Became juice.", "Έγινε χυμός." } }, { "f.Salad", new[] { "Became fruit salad.", "Έγινε φρουτοσαλάτα." } }, { "f.Jam", new[] { "Became jam.", "Έγινε μαρμελάδα." } }, { "f.Left", new[] { "Was left on the beach.", "Έμεινε στην παραλία." } },
            { "f.Sailed", new[] { "Sailed home.", "Γύρισε σπίτι." } }, { "f.Floated", new[] { "Floated home in a life jacket.", "Γύρισε σπίτι με σωσίβιο." } }, { "f.Stole", new[] { "Stole the raft.", "Έκλεψε τη σχεδία." } },
            { "d.HidFish", new[] { "hid food", "έκρυψε φαγητό" } }, { "d.HidWater", new[] { "hid water", "έκρυψε νερό" } }, { "d.Crab", new[] { "put a crab in {0} bed", "έβαλε καβούρι στο κρεβάτι {0}" } }, { "d.Shot", new[] { "shot at {0}", "πυροβόλησε {0}" } }, { "d.Looked", new[] { "looked in {0} bag", "κοίταξε στην τσάντα {0}" } },
            { "d.StoleItem", new[] { "stole from {0} bag: {1}", "έκλεψε από την τσάντα {0}: {1}" } }, { "d.TriedRaft", new[] { "tried to steal the raft", "πήγε να κλέψει τη σχεδία" } }, { "d.EmptyBox", new[] { "gave {0} an empty box", "ξεγέλασε {0} με άδειο κουτί" } }, { "d.JunkBox", new[] { "gave {0} a box with: {1}", "ξεγέλασε {0} με κουτί που είχε: {1}" } }, { "times", new[] { "{0} ({1} times)", "{0} ({1} φορές)" } },
            { "again", new[] { "Play again", "Ξανά" } }, { "change", new[] { "Change players", "Άλλοι παίκτες" } },

            // Items: name, then what it does
            { "item.Food", new[] { "1 food", "1 φαγητό" } }, { "item.Water", new[] { "1 water", "1 νερό" } },
            { "item.Tin", new[] { "Tinned beans", "Κονσέρβα φασόλια" } }, { "info.Tin", new[] { "2 hidden food. Saves you when food runs out.", "2 κρυφό φαγητό. Σε σώνει όταν τελειώσει το φαγητό." } },
            { "item.Bottle", new[] { "Sealed bottle", "Σφραγισμένο μπουκάλι" } }, { "info.Bottle", new[] { "2 hidden water. Saves you when water runs out.", "2 κρυφό νερό. Σε σώνει όταν τελειώσει το νερό." } },
            { "item.Planks", new[] { "Planks", "Σανίδες" } }, { "info.Planks", new[] { "3 wood for the raft.", "3 ξύλα για τη σχεδία." } },
            { "item.Crab", new[] { "Crab", "Καβούρι" } }, { "info.Crab", new[] { "Put it in a bed. That fruit misses tomorrow. Nobody learns who did it.", "Βάλ' το σε ένα κρεβάτι. Το φρούτο χάνει την αυριανή μέρα. Κανείς δεν μαθαίνει ποιος το έκανε." } },
            { "item.Spy", new[] { "Spyglass", "Κιάλι" } }, { "info.Spy", new[] { "Look inside one bag.", "Κοίτα μέσα σε μία τσάντα." } },
            { "item.Hook", new[] { "Fishing hook", "Αγκίστρι" } }, { "info.Hook", new[] { "Steal one hidden thing from a bag.", "Κλέψε ένα κρυφό πράγμα από μία τσάντα." } },
            { "item.Baro", new[] { "Barometer", "Βαρόμετρο" } }, { "info.Baro", new[] { "Shows how many days until the storm.", "Δείχνει σε πόσες μέρες έρχεται η μπόρα." } },
            { "item.Jacket", new[] { "Life jacket", "Σωσίβιο" } }, { "info.Jacket", new[] { "Gets you home without a raft seat.", "Σε πάει σπίτι χωρίς θέση στη σχεδία." } },
            { "item.Bat", new[] { "Baseball bat", "Ρόπαλο" } }, { "info.Bat", new[] { "Point with both hands. Your vote counts twice.", "Δείχνεις με δύο χέρια. Η ψήφος σου μετράει διπλά." } },
            { "item.Gun", new[] { "Gun", "Πιστόλι" } }, { "info.Gun", new[] { "Shoots a fruit at once and takes its bag. Everyone hears it.", "Πυροβολεί αμέσως ένα φρούτο και παίρνει την τσάντα του. Το ακούνε όλοι." } },
            { "item.Bullet", new[] { "Bullet", "Σφαίρα" } }, { "info.Bullet", new[] { "1 shot. Worth nothing without the gun.", "1 βολή. Χωρίς πιστόλι δεν αξίζει τίποτα." } },
            { "item.Pan", new[] { "Frying pan", "Τηγάνι" } }, { "info.Pan", new[] { "Stops 1 bullet. Works by itself.", "Σταματάει 1 σφαίρα από μόνο του." } },
            { "item.Keys", new[] { "Porsche keys", "Κλειδιά Porsche" } }, { "info.Keys", new[] { "Useless. The Porsche is parked at home.", "Άχρηστα. Η Porsche είναι στο σπίτι." } },
            { "item.Ticket", new[] { "Winning lottery ticket", "Τυχερό λαχείο" } }, { "info.Ticket", new[] { "Useless. The shop is 900 km away.", "Άχρηστο. Το πρακτορείο είναι 900 χλμ. μακριά." } },
            { "item.Brush", new[] { "Toilet brush", "Βουρτσάκι τουαλέτας" } }, { "info.Brush", new[] { "Useless. Also used.", "Άχρηστο. Και μεταχειρισμένο." } },
            { "item.Pants", new[] { "Old underpants", "Παλιό σώβρακο" } }, { "info.Pants", new[] { "Useless. Not even yours.", "Άχρηστο. Ούτε καν δικό σου." } },
            { "nothing", new[] { "nothing", "τίποτα" } }
        };

        public static readonly string[][] Rules =
        {
            new[] { "The phone goes around once a day. Pick one job in secret: fish, water, wood or the wreck.", "Το κινητό κάνει έναν γύρο τη μέρα. Διάλεξε κρυφά μία δουλειά: ψάρεμα, νερό, ξύλα ή ναυάγιο." },
            new[] { "You can hide 1 of what you bring back. Hidden rations save you later.", "Μπορείς να κρύψεις 1 από όσα φέρνεις. Τα κρυμμένα σε σώζουν αργότερα." },
            new[] { "Everyone eats 1 food and drinks 1 water each night. When the camp runs short, count to 3 and point. The fruit with the most fingers becomes dinner.", "Κάθε νύχτα ο καθένας τρώει 1 φαγητό και πίνει 1 νερό. Αν δεν φτάνουν, μετράτε ως το 3 και δείχνετε. Το φρούτο με τα περισσότερα δάχτυλα γίνεται βραδινό." },
            new[] { "Fruits that were eaten still point.", "Οι φαγωμένοι συνεχίζουν να δείχνουν." },
            new[] { "6 wood builds 1 raft seat. When everyone has a seat, 1 food and 1 water, you all sail home.", "6 ξύλα φτιάχνουν 1 θέση στη σχεδία. Όταν όλοι έχουν θέση, 1 φαγητό και 1 νερό, γυρίζετε σπίτι." },
            new[] { "The storm lands on day 5, 6 or 7. That night the raft leaves with whoever fits.", "Η μπόρα έρχεται τη μέρα 5, 6 ή 7. Εκείνη τη νύχτα η σχεδία φεύγει με όσους χωράνε." },
            new[] { "Once the raft seats half the camp, thieves can steal it. Their number must equal the number of seats. Otherwise they are caught by name.", "Όταν η σχεδία χωράει τους μισούς, μπορεί να κλαπεί. Οι κλέφτες πρέπει να είναι όσοι και οι θέσεις. Αλλιώς αποκαλύπτονται." },
            new[] { "Once per turn you may trade a sealed box. Both sides may lie about what is in it.", "Μία φορά σε κάθε σειρά μπορείς να ανταλλάξεις ένα κλειστό κουτί. Και οι δύο μπορείτε να πείτε ψέματα." },
            new[] { "Everyone starts with 2 secret items, and one player has a loaded gun. A shot lands at once and everyone hears it.", "Όλοι ξεκινούν με 2 κρυφά πράγματα και ένας έχει γεμάτο πιστόλι. Η βολή πέφτει αμέσως και την ακούνε όλοι." },
            new[] { "From day 2 on, a turn lasts 15 seconds. You can switch the timer off.", "Από τη μέρα 2 κάθε σειρά κρατάει 15 δευτερόλεπτα. Ο χρόνος μπορεί να κλείσει." }
        };
    }
}
