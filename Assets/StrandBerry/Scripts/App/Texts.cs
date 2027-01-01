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

        static readonly Dictionary<string, string[]> words = new Dictionary<string, string[]>
        {
            // Home
            { "pick", new[] { "Tap your fruit in seating order", "Διαλέξτε φρούτα με τη σειρά που κάθεστε" } },
            { "timerOn", new[] { "Timer {0} s", "{0} δευτ." } }, { "timerOff", new[] { "Timer off", "Χωρίς χρόνο" } },
            { "soundOn", new[] { "Sound on", "Ήχος" } }, { "musicOff", new[] { "No music", "Μόνο ήχοι" } }, { "soundOff", new[] { "Sound off", "Σίγαση" } },
            { "rules", new[] { "Rules", "Κανόνες" } }, { "language", new[] { "Ελληνικά", "English" } },
            { "few", new[] { "At least 2 fruits", "Τουλάχιστον 2 φρούτα" } }, { "start", new[] { "Start with {0} players", "Πάμε, {0} παίκτες" } },
            { "bots", new[] { "Practice with {0} bots", "Εξάσκηση με {0} μποτ" } }, { "resume", new[] { "Continue, day {0}", "Συνέχεια, μέρα {0}" } },
            { "back", new[] { "Back", "Πίσω" } }, { "next", new[] { "Next", "Επόμενο" } },

            // Heads-up display
            { "food", new[] { "food", "φαγητό" } }, { "water", new[] { "water", "νερό" } }, { "the.Food", new[] { "food", "φαγητό" } }, { "the.Water", new[] { "water", "νερό" } },
            { "fits", new[] { "Raft fits {0} of {1}", "Χωράει {0} από {1}" } },
            { "seatsOf", new[] { "{0} of {1}", "{0} στις {1}" } }, { "seats", new[] { "raft seats", "θέσεις" } }, { "day", new[] { "Day {0}", "Μέρα {0}" } },
            { "stormTonight", new[] { "Storm tonight", "Απόψε!" } }, { "stormFrom", new[] { "Storm from {0}", "Μπόρα από {0}" } }, { "stormNear", new[] { "Storm is close", "Έρχεται μπόρα" } },

            // Passing the phone
            { "rainToday", new[] { "{0}: {1} to {2} water per trip", "{0}: {1} έως {2} νερό τη φορά" } }, { "rain0", new[] { "Dry day", "Ξηρασία" } }, { "rain1", new[] { "Light rain", "Ψιχάλα" } }, { "rain2", new[] { "Rainy day", "Βροχή" } }, { "rain3", new[] { "Heavy rain", "Δυνατή βροχή" } },
            { "lastDay", new[] { "Last day. The raft leaves tonight.", "Τελευταία μέρα. Η σχεδία φεύγει απόψε." } },
            { "yourTurn", new[] { "Your turn", "Σειρά σου" } }, { "passTo", new[] { "Pass to", "Δώσε το κινητό" } },
            { "hold", new[] { "Hold to open", "Κράτα πατημένο" } }, { "holding", new[] { "Keep holding", "Κράτα λίγο ακόμα" } },
            { "quit", new[] { "End game", "Τέλος παιχνιδιού" } },

            { "washed", new[] { "Washed up from the wreck", "Ξεβράστηκε από το ναυάγιο" } },
            { "tag.hungry", new[] { "Hungry", "Πεινάει" } },
            { "tag.sick", new[] { "Bitten", "Δαγκωμένο" } },
            { "weak.hungry", new[] { "Hungry! One more night kills", "Πείνα! Άλλη μία = τέλος" } },
            { "weak.sick", new[] { "Snake bite! Hunger kills now", "Δάγκωμα! Η πείνα τώρα σκοτώνει" } },
            { "weakYou.hungry", new[] { "No dinner or a snake bite kills you!", "Νύχτα πείνας ή φίδι σε σκοτώνει!" } },
            { "weakYou.sick", new[] { "Snake bite! Hunger kills you.", "Δάγκωμα! Η πείνα σε σκοτώνει." } },
            { "snakeKills", new[] { "{0} did not survive the snake", "{0} δεν άντεξε το φίδι" } },
            { "snakeKillsInfo", new[] { "Hungry and bitten is too much for one fruit.", "Πείνα και δάγκωμα μαζί δεν αντέχονται." } },
            // A turn
            { "what", new[] { "What do you do today, {0}?", "Τι κάνεις σήμερα, {0};" } },
            { "fish", new[] { "Fish", "Ψάρεμα" } }, { "fishInfo", new[] { "1 to {0} food", "1 έως {0} φαγητό" } }, { "waterJob", new[] { "Water", "Νερό" } }, { "waterInfo", new[] { "{0}: {1} to {2}", "{0}: {1} έως {2}" } },
            { "wood", new[] { "Wood", "Ξύλα" } }, { "woodInfo", new[] { "Next seat needs {0}", "Επόμενη θέση: {0}" } }, { "wreck", new[] { "Wreck", "Ναυάγιο" } }, { "wreckInfo", new[] { "Break 1 of 3 open", "Σπάσε 1 από 3" } },
            { "steal", new[] { "Steal the raft", "Κλέψε τη σχεδία" } },
            { "bag", new[] { "Your secret bag", "Η κρυφή σου τσάντα" } },
            { "hiddenFood", new[] { "{0} hidden food", "{0} κρυφό φαγητό" } }, { "hiddenWater", new[] { "{0} hidden water", "{0} κρυφό νερό" } },
            { "give", new[] { "Give 1", "Δώσε 1" } }, { "use", new[] { "Use", "Χρήση" } }, { "aim", new[] { "Aim", "Στόχος" } },
            { "gave", new[] { "1 {0} for the camp. Nobody knows it was you.", "1 {0} για την κατασκήνωση. Κανείς δεν ξέρει ότι ήσουν εσύ." } },
            { "aimCrab", new[] { "Whose bed gets the crab?", "Σε ποιο κρεβάτι;" } },
            { "pinched", new[] { "Crab in the bed!", "Καβούρι στο κρεβάτι!" } }, { "pinchedInfo", new[] { "Nobody saw who did it.", "Κανείς δεν είδε ποιος το έκανε." } },
            { "pinchedWho1", new[] { "{0} got pinched and misses today.", "{0} τσιμπήθηκε και χάνει τη μέρα." } }, { "pinchedWho2", new[] { "{0} got pinched and miss today.", "{0}: τσιμπήθηκαν και χάνουν τη μέρα." } },
            { "aimAt", new[] { "{0}: who gets it?", "{0}: σε ποιον;" } },

            // The trade page
            { "tradeAsk", new[] { "Trade a sealed box?", "Ανταλλάσσεις ένα κουτί;" } },
            { "hintBullet", new[] { "Your gun needs a bullet. Somebody here has one.", "Το πιστόλι σου θέλει σφαίρα. Κάποιος εδώ έχει." } },
            { "hintNoBullet", new[] { "Your gun needs a bullet. Nobody has one yet.", "Το πιστόλι σου θέλει σφαίρα. Κανείς δεν έχει ακόμα." } },
            { "hintGun", new[] { "Your bullet needs a gun. Somebody here has one.", "Η σφαίρα σου θέλει πιστόλι. Κάποιος εδώ έχει." } },
            { "hintNoGun", new[] { "Your bullet needs a gun. Nobody has one yet.", "Η σφαίρα σου θέλει πιστόλι. Κανείς δεν έχει ακόμα." } },
            { "hintWater", new[] { "Extra water saves you. Somebody hides some.", "Το κρυφό νερό σε σώζει. Κάποιος έχει." } },
            { "hintFood", new[] { "Extra food saves you. Somebody hides some.", "Το κρυφό φαγητό σε σώζει. Κάποιος έχει." } },
            { "hintThing", new[] { "Somebody here has: {0}.", "Κάποιος εδώ έχει: {0}." } },
            { "hintAny", new[] { "Extra food and water always help. Ask around.", "Το κρυφό φαγητό και νερό πάντα βοηθούν. Ρώτα." } },
            { "noTrade", new[] { "No trade. End turn", "Χωρίς ανταλλαγή. Τέλος σειράς" } },
            { "endTurn", new[] { "End turn", "Τέλος σειράς" } },
            { "tradeDone", new[] { "One trade per turn. Done.", "Μία ανταλλαγή ανά σειρά. Έγινε." } },
            { "bagEmpty", new[] { "Empty. The sea brings 1 thing every turn.", "Άδεια. Η θάλασσα φέρνει 1 πράγμα ανά σειρά." } },

            // The small games
            { "fishTap", new[] { "Tap a fish!", "Πιάσε ένα ψάρι!" } },
            { "fishHelp", new[] { "One try. Tap a fish or just in front of it. Small {0}, medium {1}, big {2}, miss 1.", "Μία προσπάθεια. Πάτα πάνω του ή λίγο μπροστά. Μικρό {0}, μεσαίο {1}, μεγάλο {2}, αστοχία 1." } },
            { "fish0", new[] { "A small one.", "Ένα μικρό." } },
            { "fish1", new[] { "A good one.", "Ένα καλό." } },
            { "fish2", new[] { "The big one!", "Το μεγάλο!" } },
            { "fishMiss", new[] { "Missed! But a tiny one bit.", "Αστόχησες! Τσίμπησε όμως ένα μικροσκοπικό." } },
            { "fishNear", new[] { "So close! It slipped off, but a tiny one bit.", "Παραλίγο! Ξέφυγε, τσίμπησε όμως ένα μικροσκοπικό." } },
            { "waterHelp", new[] { "Hold to fill, let go at a number. {0} is hard. A spill leaves {1}.", "Κράτα για να γεμίσει, άφησε σε έναν αριθμό. Το {0} είναι δύσκολο. Αν χυθεί, μένει {1}." } },
            { "waterFull", new[] { "Filled to the top!", "Γεμάτο ως πάνω!" } },
            { "waterSafe", new[] { "You played it safe.", "Έπαιξες με ασφάλεια." } },
            { "waterSpilled", new[] { "It spilled over.", "Ξεχείλισε." } },
            { "walk0", new[] { "Deeper into the jungle", "Πιο βαθιά στη ζούγκλα" } },
            { "walk1", new[] { "Something moves", "Κάτι κουνιέται" } },
            { "walk2", new[] { "Do not breathe", "Μην αναπνέεις" } },
            { "crateTap", new[] { "Break one open", "Σπάσε ένα" } },
            { "crateHelp", new[] { "Tap it 3 times.", "Πάτα το 3 φορές." } },
            { "crateRest", new[] { "In the other two: {0}.", "Στα άλλα δύο: {0}." } },

            // The numbers of the night
            { "stock", new[] { "Dinner for {0}", "Βραδινό για {0}" } },
            { "stockLast", new[] { "The raft leaves. {0} want a place.", "Η σχεδία φεύγει. Θέλουν θέση {0}." } },
            { "enough", new[] { "Enough", "Φτάνει" } },
            { "c.had", new[] { "in camp", "υπήρχαν" } },
            { "c.got", new[] { "collected", "ήρθαν" } },
            { "c.drink", new[] { "drunk tonight", "πίνουμε" } },
            { "c.eat", new[] { "eaten tonight", "τρώμε" } },
            { "c.raft", new[] { "raft needs", "θέλει η σχεδία" } },
            { "c.missing", new[] { "missing", "λείπουν" } },
            { "c.left", new[] { "left", "μένουν" } },
            { "c.wood", new[] { "wood now", "ξύλα τώρα" } },
            { "c.more", new[] { "still needed", "λείπουν" } },
            { "raftShort", new[] { "Not everyone can leave.", "Δεν μπορούν να φύγουν όλοι." } },
            { "raftTakes", new[] { "Each place on the raft takes 1.", "Κάθε θέση στη σχεδία θέλει 1." } },
            { "tomorrowOk", new[] { "Tomorrow needs {0}. Covered.", "Αύριο θέλουμε {0}. Φτάνουν." } },
            { "tomorrowMore", new[] { "Tomorrow needs {0}. Collect {1} more.", "Αύριο θέλουμε {0}. Μαζέψτε άλλα {1}." } },
            { "raft", new[] { "Raft", "Σχεδία" } },
            { "campHas", new[] { "{0} / {1} tonight", "{0} / {1} απόψε" } }, { "seatsHas", new[] { "{0} / {1} seats", "{0} / {1} θέσεις" } },
            { "wreckHas", new[] { "Guns, bullets, bats, junk", "Όπλα, σφαίρες, σαβούρα" } },

            // What an item did
            { "did.Planks", new[] { "Planks are on the raft.", "Οι σανίδες μπήκαν στη σχεδία." } },
            { "did.Crab", new[] { "The crab is in {1} bed. {0} misses tomorrow.", "Το καβούρι είναι στο κρεβάτι {1}. {0} δεν παίζει αύριο." } },
            { "bagOf", new[] { "{0} bag", "Η τσάντα {0}" } }, { "empty", new[] { "Empty", "Άδεια" } },
            { "fromBag", new[] { "Stolen from {0} bag", "Κλεμμένο από την τσάντα {0}" } }, { "did.Hook0", new[] { "{0} bag was empty.", "Άδεια η τσάντα {0}." } },
            { "bagYours", new[] { "{0} bag is yours", "Η τσάντα {0} είναι δική σου" } }, { "did.GunPan", new[] { "The bullet bounced off a frying pan.", "Η σφαίρα χτύπησε σε τηγάνι." } },

            // Results of a job
            { "waitRaft", new[] { "You wait by the raft", "Περιμένεις δίπλα στη σχεδία" } },
            { "goBack", new[] { "Go back", "Άλλαξα γνώμη" } }, { "doIt", new[] { "Do it", "Το κάνω" } }, { "toBag", new[] { "Put it in your bag", "Στην τσάντα" } },
            { "bite", new[] { "Snake bite", "Σε δάγκωσε φίδι" } }, { "biteInfo", new[] { "You keep only 1 wood and miss tomorrow. Go hungry before you heal and you die.", "Κρατάς μόνο 1 ξύλο και δεν παίζεις αύριο. Αν πεινάσεις πριν γίνεις καλά, πεθαίνεις." } }, { "limp", new[] { "Limp back", "Γύρνα κουτσαίνοντας" } },
            { "logs1", new[] { "{0} log", "{0} ξύλο" } }, { "logs2", new[] { "{0} logs", "{0} ξύλα" } }, { "logRisk", new[] { "Go deeper? 1 in {0} for a snake.", "Πιο βαθιά; Φίδι: 1 στις {0}." } }, { "logFull", new[] { "5 logs. You can't carry more.", "5 ξύλα. Δεν σηκώνεις άλλο." } },
            { "more", new[] { "Go deeper", "Πιο βαθιά" } }, { "takeBack", new[] { "Take {0} back", "Φέρε {0} πίσω" } },
            { "gotFood", new[] { "You got {0} food", "Βρήκες {0} φαγητό" } }, { "gotWater", new[] { "You got {0} water", "Βρήκες {0} νερό" } }, { "gotInfo", new[] { "The camp only sees the total.", "Οι άλλοι βλέπουν μόνο το σύνολο." } },
            { "hide", new[] { "Hide 1, give {0}", "Κρύψε 1, δώσε {0}" } }, { "giveAll", new[] { "Give all {0}", "Δώσε και τα {0}" } }, { "giveIt", new[] { "Give it", "Δώσ' το" } },

            // Trade
            { "box", new[] { "What goes in the box?", "Τι βάζεις στο κουτί;" } }, { "boxInfo", new[] { "Say out loud what is in it. You may lie.", "Πες δυνατά τι έχει. Μπορείς να πεις ψέματα." } },
            { "offer", new[] { "{0} offers a sealed box", "{0} σου δίνει κλειστό κουτί" } }, { "offerInfo", new[] { "Ask what is inside. Then fill your own box or say no.", "Ρώτα τι έχει μέσα. Μετά γέμισε το δικό σου ή πες όχι." } }, { "refuse", new[] { "No trade", "Δεν ανταλλάσσω" } },
            { "accept", new[] { "Trade", "Ανταλλάσσω" } }, { "opening", new[] { "Opening...", "Ανοίγει..." } },
            { "offerEmpty", new[] { "Your bag is empty. Nothing to trade.", "Άδεια τσάντα. Δεν έχεις κάτι να δώσεις." } }, { "tradeEmpty", new[] { "Your bag is empty. Find something to trade.", "Άδεια τσάντα. Βρες κάτι για ανταλλαγή." } },
            { "opened", new[] { "In the box: {0}", "Στο κουτί: {0}" } }, { "openedInfo", new[] { "Keep a straight face.", "Μη δείξεις τίποτα." } }, { "refused", new[] { "{0} said no.", "{0} είπε όχι." } },

            // Shots
            { "bang", new[] { "BANG!", "ΜΠΑΜ!" } }, { "jam", new[] { "{0} is jam", "{0} έγινε μαρμελάδα" } }, { "jamInfo", new[] { "{0} fired and took the bag.", "{0} πυροβόλησε και πήρε την τσάντα." } },
            { "clang", new[] { "CLANG!", "ΝΤΑΝΓΚ!" } }, { "pan", new[] { "{0} had a frying pan", "{0} είχε τηγάνι" } }, { "panInfo", new[] { "{0} fired. The pan took the bullet.", "{0} πυροβόλησε. Το τηγάνι σταμάτησε τη σφαίρα." } },

            // Night
            { "night", new[] { "Night {0}", "Νύχτα {0}" } }, { "stormHere", new[] { "The storm is here", "Η μπόρα έφτασε" } },
            { "r.shot", new[] { "{0} shot {1}.", "{0} πυροβόλησε {1}." } }, { "r.few", new[] { "{0} tried to steal the raft. It needed {1} thieves.", "Απόπειρα κλοπής: {0}. Χρειάζονταν {1} κλέφτες." } }, { "r.many", new[] { "{0} all tried to steal the raft. Seats: {1}. It lost a seat.", "Απόπειρα κλοπής: {0}. Θέσεις: {1}. Η σχεδία έχασε μία θέση." } },
            { "nightSub", new[] { "What happened today:", "Τι έγινε σήμερα:" } },
            { "r.Water0", new[] { "Nobody went for water.", "Κανείς δεν πήγε για νερό." } },
            { "r.Water1", new[] { "1 fruit brought back {1} water.", "1 φρούτο έφερε {1} νερό." } },
            { "r.Water2", new[] { "{0} fruits brought back {1} water.", "{0} φρούτα έφεραν {1} νερό." } },
            { "r.Fish0", new[] { "Nobody went fishing.", "Κανείς δεν πήγε για ψάρεμα." } },
            { "r.Fish1", new[] { "1 fruit brought back {1} food.", "1 φρούτο έφερε {1} φαγητό." } },
            { "r.Fish2", new[] { "{0} fruits brought back {1} food.", "{0} φρούτα έφεραν {1} φαγητό." } },
            { "r.Wood0", new[] { "Nobody went for wood.", "Κανείς δεν πήγε για ξύλα." } },
            { "r.Wood1", new[] { "1 fruit brought back {1} wood.", "1 φρούτο έφερε ξύλα: {1}." } },
            { "r.Wood2", new[] { "{0} fruits brought back {1} wood.", "{0} φρούτα έφεραν ξύλα: {1}." } },
            { "r.Wreck0", new[] { "Nobody searched the wreck.", "Κανείς δεν έψαξε το ναυάγιο." } },
            { "r.Wreck1", new[] { "1 fruit searched the wreck in secret.", "1 φρούτο έψαξε κρυφά το ναυάγιο." } },
            { "r.Wreck2", new[] { "{0} fruits searched the wreck in secret.", "{0} φρούτα έψαξαν κρυφά το ναυάγιο." } },
            { "r.shotPan", new[] { "{0} shot at {1}. A frying pan stopped the bullet.", "{0} πυροβόλησε {1}. Ένα τηγάνι σταμάτησε τη σφαίρα." } },
            { "r.snakeDead", new[] { "Hungry and bitten. Dead: {0}.", "Πείνα και δάγκωμα. Πέθανε: {0}." } },
            { "r.bitten", new[] { "Snake bite: {0}. No turn tomorrow, and a hungry night kills.", "Δάγκωμα φιδιού: {0}. Χωρίς σειρά αύριο, και μια νύχτα πείνας σκοτώνει." } }, { "r.crab", new[] { "Crab in the bed: {0}. No turn tomorrow. Nobody saw who did it.", "Καβούρι στο κρεβάτι: {0}. Χωρίς σειρά αύριο. Κανείς δεν είδε ποιος το έκανε." } },
            { "Water", new[] { "Water", "Νερό" } }, { "Food", new[] { "Food", "Φαγητό" } }, { "short", new[] { "{0} short", "Λείπουν {0}" } },
            { "run", new[] { "Run for the raft", "Όλοι στη σχεδία" } }, { "noWater", new[] { "Not enough water", "Δεν φτάνει το νερό" } }, { "noFood", new[] { "Not enough food", "Δεν φτάνει το φαγητό" } }, { "sleep", new[] { "Eat, drink, sleep", "Φαΐ, νερό, ύπνος" } },

            // Share or betray, when something runs out
            { "v.Water", new[] { "Who becomes juice?", "Ποιος θα γίνει χυμός;" } },
            { "v.Food", new[] { "Who becomes fruit salad?", "Ποιος θα γίνει φρουτοσαλάτα;" } },
            { "raftHas", new[] { "Seats {0}, food {1}, water {2}, fruits {3}.", "Θέσεις {0}, φαγητό {1}, νερό {2}, φρούτα {3}." } },
            { "p.Water", new[] { "Water: {0} for {1}", "Νερό: {0} για {1}" } }, { "p.Food", new[] { "Food: {0} for {1}", "Φαγητό: {0} για {1}" } }, { "p.Raft", new[] { "Not everyone fits on the raft", "Δεν χωράνε όλοι στη σχεδία" } },
            { "p.info", new[] { "In secret, everyone shares or betrays.", "Κρυφά, ο καθένας μοιράζεται ή προδίδει." } },
            { "p.raftInfo", new[] { "In secret, everyone waits or pushes.", "Κρυφά, ο καθένας περιμένει ή σπρώχνει." } },
            { "p.already", new[] { "A hungry night kills now: {0}.", "Μια νύχτα πείνας τώρα σκοτώνει: {0}." } },
            { "p.bat", new[] { "Has a bat and wins a fight: {0}.", "Έχει ρόπαλο και κερδίζει τον καβγά: {0}." } },
            { "p.go", new[] { "Choose in secret", "Κρυφή επιλογή" } },
            { "p.ask", new[] { "Share or betray?", "Μοιράζεσαι ή προδίδεις;" } }, { "p.askRaft", new[] { "Wait or push?", "Περιμένεις ή σπρώχνεις;" } },
            { "p.weak.hungry", new[] { "You are already hungry. Go hungry tonight and you die.", "Πεινάς ήδη. Χωρίς βραδινό απόψε, πεθαίνεις." } },
            { "p.weak.sick", new[] { "The snake bit you. Go hungry tonight and you die.", "Σε δάγκωσε φίδι. Χωρίς βραδινό απόψε, πεθαίνεις." } },
            { "p.share", new[] { "Share", "Μοιράζομαι" } }, { "p.shareInfo", new[] { "If all share, nobody is eaten but all go hungry.", "Αν μοιραστούν όλοι, δεν τρώγεται κανείς, αλλά πεινάτε όλοι." } },
            { "p.betray", new[] { "Or betray", "Ή προδίδω" } }, { "p.betrayInfo", new[] { "Tap who becomes dinner. Betray each other and nobody is eaten: all food and water spills, and you go hungry.", "Πάτα ποιος γίνεται βραδινό. Αν προδώσετε ο ένας τον άλλον, δεν τρώγεται κανείς: χύνονται όλα και πεινάτε." } },
            { "p.betrayMany", new[] { "Tap who becomes dinner. The most betrayed is eaten. If {0} or more betray, you fight: everything spills and all go hungry.", "Πάτα ποιος γίνεται βραδινό. Τρώγεται όποιος προδοθεί πιο πολύ. Αν προδώσουν {0} ή παραπάνω, καβγάς: χύνονται όλα και πεινάτε όλοι." } },
            { "p.after", new[] { "After you", "Περάστε" } }, { "p.afterInfo", new[] { "If nobody pushes, luck picks who sails.", "Αν δεν σπρώξει κανείς, αποφασίζει η τύχη." } },
            { "p.push", new[] { "Push", "Σπρώχνω" } }, { "p.pushInfo", new[] { "You take a place. If too many push, they fall into the sea.", "Παίρνεις θέση. Αν σπρώξουν πολλοί, πέφτουν στη θάλασσα." } },
            { "p.truth", new[] { "Who can you trust?", "Ποιον εμπιστεύεσαι;" } },
            { "p.didShare", new[] { "shared", "μοιράστηκε" } }, { "p.didBetray", new[] { "betrayed {0}", "πρόδωσε {0}" } }, { "p.didAfter", new[] { "waited", "περίμενε" } }, { "p.didPush", new[] { "pushed", "έσπρωξε" } },
            { "p.saved", new[] { "Safe for tonight. The betrayal failed.", "Γλίτωσε για απόψε. Η προδοσία απέτυχε." } },
            { "p.both", new[] { "You betrayed each other!", "Προδώσατε ο ένας τον άλλον!" } },
            { "p.manyBetrayed", new[] { "{0} betrayed. Fight!", "Πρόδωσαν {0}. Καβγάς!" } },
            { "p.clash", new[] { "Both betrayed. Fight!", "Προδώσατε και οι δύο. Καβγάς!" } },
            { "p.clashMany", new[] { "{0} betrayed. Fight!", "Πρόδωσαν {0}. Καβγάς!" } },
            { "p.allShared", new[] { "Everyone shared. Nobody is eaten.", "Μοιράστηκαν όλοι. Δεν τρώγεται κανείς." } },
            { "p.named", new[] { "Betrayed: {0}", "Προδόθηκε: {0}" } },
            { "p.batWins", new[] { "{0} wins the fight with the bat.", "{0} κερδίζει τον καβγά με το ρόπαλο." } },
            { "p.nobodyWon", new[] { "Nobody won. Nobody is eaten.", "Δεν νίκησε κανείς. Δεν τρώγεται κανείς." } },
            { "p.lostFood", new[] { "All food lost", "Χάθηκε το φαΐ" } },
            { "p.lostWater", new[] { "All water lost", "Χύθηκε το νερό" } },
            { "p.fightHungry", new[] { "Hungry tonight: {0}", "Χωρίς βραδινό: {0}" } },
            { "p.fightWarn", new[] { "One more hungry night and you die.", "Άλλη μία νύχτα πείνας και πεθαίνετε." } },
            { "p.fightDead", new[] { "Dead: {0}", "Πέθανε: {0}" } },
            { "p.fightDeadWhy", new[] { "Already hungry or bitten, and now no dinner.", "Ήδη πείνα ή δάγκωμα, και τώρα χωρίς βραδινό." } },
            { "p.hungry", new[] { "Hungry tonight: {0}", "Χωρίς βραδινό: {0}" } }, { "p.hungryInfo", new[] { "Another hungry night in a row kills. So does a snake bite.", "Άλλη μία νύχτα πείνας στη σειρά σκοτώνει. Το ίδιο και ένα φίδι." } },
            { "p.starved", new[] { "Too weak to survive: {0}", "Δεν άντεξε άλλο: {0}" } }, { "p.allAte", new[] { "Everyone had a hidden ration", "Όλοι είχαν κρύψει κάτι" } },
            { "p.ateFood", new[] { "Ate hidden food: {0}.", "Έφαγε κρυφό φαγητό: {0}." } }, { "p.ateWater", new[] { "Drank hidden water: {0}.", "Ήπιε κρυφό νερό: {0}." } },
            { "p.sails", new[] { "On the raft: {0}", "Στη σχεδία: {0}" } },
            { "p.fell", new[] { "Pushed and fell into the sea: {0}.", "Έσπρωξαν και έπεσαν στη θάλασσα: {0}." } }, { "p.left", new[] { "Stays on the beach: {0}.", "Μένει στην παραλία: {0}." } },
            { "stealPact1", new[] { "1 thief with {1} hidden food and {1} water", "1 κλέφτης με {1} κρυφό φαγητό και {1} νερό" } }, { "stealPact2", new[] { "{0} thieves, each with {1} hidden food and {1} water", "{0} κλέφτες, καθένας με {1} φαγητό και {1} νερό" } },
            { "watch", new[] { "Watch the raft", "Φύλα τη σχεδία" } }, { "watchInfo", new[] { "No job today, but no thief gets away", "Χωρίς δουλειά, αλλά κανείς δεν κλέβει" } }, { "watchNow", new[] { "Somebody has packed enough to sail off!", "Κάποιος έχει μαζέψει αρκετά για να φύγει!" } },
            { "watchRaft", new[] { "You watch the raft", "Φυλάς τη σχεδία" } }, { "watchWait", new[] { "You bring nothing today. Any thief tonight is caught, and the camp gets the hidden food and water.", "Σήμερα δεν φέρνεις τίποτα. Όποιος πάει να κλέψει πιάνεται, και η κατασκήνωση παίρνει το κρυφό φαγητό και νερό." } },
            { "r.stolen1", new[] { "{0} sailed off with the raft! Build a new one.", "Έφυγε με τη σχεδία: {0}! Φτιάξτε καινούρια." } }, { "r.stolen2", new[] { "{0} sailed off with the raft and its {1} seats! Build a new one.", "Έφυγαν με τη σχεδία και τις {1} θέσεις της: {0}! Φτιάξτε καινούρια." } },
            { "waitPact", new[] { "Thieves needed: exactly {0}. If somebody watches the raft, you lose all your hidden food and water.", "Κλέφτες που χρειάζονται: ακριβώς {0}. Αν φυλάει κάποιος, χάνεις όλο το κρυφό φαγητό και νερό." } },
            { "r.watch", new[] { "Watched the raft: {0}. No thief came.", "Φύλαξε τη σχεδία: {0}. Δεν ήρθε κλέφτης." } }, { "r.watchGot", new[] { "On watch: {0}. Caught stealing: {1}. The camp takes {2} food and {3} water.", "Σκοπιά: {0}. Πιάστηκε να κλέβει: {1}. Η κατασκήνωση παίρνει {2} φαγητό και {3} νερό." } },
            { "botsFew", new[] { "Practice needs 4 fruits", "Η εξάσκηση θέλει 4 φρούτα" } },
            { "f.Snake", new[] { "Died of a snake bite.", "Πέθανε από δάγκωμα φιδιού." } },
            { "f.Starved", new[] { "Died of hunger.", "Πέθανε από την πείνα." } },
            { "d.Betrayed", new[] { "betrayed {0}", "πρόδωσε {0}" } }, { "d.Pushed", new[] { "pushed at the raft", "έσπρωξε στη σχεδία" } },
            { "a.Traitor", new[] { "Backstabber", "Πισώπλατο μαχαίρι" } }, { "a2.Traitor", new[] { "Betrayals: {0}", "Προδοσίες: {0}" } },

            // Verdict
            { "x.Juice", new[] { "{0} is juice", "{0} έγινε χυμός" } }, { "x.JuiceInfo", new[] { "Everyone else drinks tonight.", "Οι άλλοι πίνουν απόψε." } }, { "x.Salad", new[] { "{0} is fruit salad", "{0} έγινε φρουτοσαλάτα" } }, { "x.SaladInfo", new[] { "Everyone else eats tonight.", "Οι άλλοι τρώνε απόψε." } }, { "inBag", new[] { "In the bag", "Στην τσάντα" } },
            { "x.SavedFood", new[] { "{0} had food hidden", "{0} είχε κρυφό φαγητό" } }, { "x.SavedWater", new[] { "{0} had water hidden", "{0} είχε κρυφό νερό" } },

            // End
            { "e.All", new[] { "Everyone left alive sails home", "Όσοι έζησαν γυρίζουν σπίτι" } }, { "e.Stolen", new[] { "The raft was stolen", "Έκλεψαν τη σχεδία" } }, { "e.Storm", new[] { "{0} of {1} got off the island", "Σώθηκαν {0} από τους {1}" } }, { "e.Nobody", new[] { "Nobody got off the island", "Δεν σώθηκε κανείς" } },
            { "truth", new[] { "What really happened", "Τι έγινε στ' αλήθεια" } }, { "straight", new[] { "Played it straight.", "Έπαιξε τίμια." } }, { "secretly", new[] { "Secretly: {0}.", "Στα κρυφά: {0}." } }, { "kept", new[] { "Kept: {0}.", "Κράτησε: {0}." } },
            { "f.None", new[] { "Was left behind.", "Έμεινε πίσω." } }, { "f.Juice", new[] { "Became juice.", "Έγινε χυμός." } }, { "f.Salad", new[] { "Became fruit salad.", "Έγινε φρουτοσαλάτα." } }, { "f.Jam", new[] { "Became jam.", "Έγινε μαρμελάδα." } }, { "f.Left", new[] { "Was left on the beach.", "Έμεινε στην παραλία." } },
            { "f.Sailed", new[] { "Sailed home.", "Γύρισε σπίτι." } }, { "f.Floated", new[] { "Floated home in a life jacket.", "Γύρισε σπίτι με σωσίβιο." } }, { "f.Stole", new[] { "Stole the raft.", "Έκλεψε τη σχεδία." } },
            { "d.HidFish", new[] { "hid food", "έκρυψε φαγητό" } }, { "d.HidWater", new[] { "hid water", "έκρυψε νερό" } }, { "d.Crab", new[] { "put a crab in {0} bed", "έβαλε καβούρι στο κρεβάτι {0}" } }, { "d.Shot", new[] { "shot at {0}", "πυροβόλησε {0}" } }, { "d.Looked", new[] { "looked in {0} bag", "κοίταξε στην τσάντα {0}" } },
            { "d.StoleItem", new[] { "stole from {0} bag: {1}", "έκλεψε από την τσάντα {0}: {1}" } }, { "d.TriedRaft", new[] { "tried to steal the raft", "πήγε να κλέψει τη σχεδία" } }, { "d.EmptyBox", new[] { "gave {0} an empty box", "ξεγέλασε {0} με άδειο κουτί" } }, { "d.JunkBox", new[] { "gave {0} a box with: {1}", "ξεγέλασε {0} με κουτί που είχε: {1}" } }, { "times", new[] { "{0} ({1} times)", "{0} ({1} φορές)" } },
            { "a.Trigger", new[] { "Fastest trigger", "Γρήγορο δάχτυλο" } },
            { "a2.Trigger", new[] { "Shots fired: {0}", "Βολές: {0}" } },
            { "a.Thief", new[] { "Captain without a crew", "Καπετάνιος χωρίς πλήρωμα" } },
            { "a2.Thief", new[] { "Raft thefts tried: {0}", "Απόπειρες για τη σχεδία: {0}" } },
            { "a.Fingers", new[] { "Sticky fingers", "Μακρύ χέρι" } },
            { "a2.Fingers", new[] { "Things stolen: {0}", "Κλοπές: {0}" } },
            { "a.Liar", new[] { "Biggest liar", "Ο μεγαλύτερος ψεύτης" } },
            { "a2.Liar", new[] { "Bad boxes sent: {0}", "Κουτιά-απάτη: {0}" } },
            { "a.Roommate", new[] { "Worst roommate", "Ο χειρότερος συγκάτοικος" } },
            { "a2.Roommate", new[] { "Crabs in beds: {0}", "Καβούρια σε κρεβάτια: {0}" } },
            { "a.Nosy", new[] { "Nosiest neighbour", "Ο πιο περίεργος γείτονας" } },
            { "a2.Nosy", new[] { "Bags opened: {0}", "Ξένες τσάντες: {0}" } },
            { "a.Snacker", new[] { "Secret snacker", "Κρυφό τσιμπολόγημα" } },
            { "a2.Snacker", new[] { "Rations hidden: {0}", "Κρυμμένες μερίδες: {0}" } },
            { "a.Snake", new[] { "Snake magnet", "Μαγνήτης για φίδια" } },
            { "a2.Snake", new[] { "Snake bites: {0}", "Δαγκώματα: {0}" } },
            { "a.Wreck", new[] { "Treasure hunter", "Κυνηγός θησαυρών" } },
            { "a2.Wreck", new[] { "Trips to the wreck: {0}", "Φορές στο ναυάγιο: {0}" } },
            { "a.Trader", new[] { "Best trader", "Ο καλύτερος έμπορος" } },
            { "a2.Trader", new[] { "Trades: {0}", "Ανταλλαγές: {0}" } },
            { "a.Wood", new[] { "Lumberjack of the island", "Ξυλοκόπος του νησιού" } },
            { "a2.Wood", new[] { "Wood brought: {0}", "Ξύλα: {0}" } },
            { "a.Fish", new[] { "Best at fishing", "Ο καλύτερος στο ψάρεμα" } },
            { "a2.Fish", new[] { "Food brought: {0}", "Φαγητό: {0}" } },
            { "a.Water", new[] { "Rain maker", "Ο άρχοντας της βροχής" } },
            { "a2.Water", new[] { "Water brought: {0}", "Νερό: {0}" } },
            { "a.Company", new[] { "Best company", "Η καλύτερη παρέα" } },
            { "a2.Company", new[] { "Was there the whole time.", "Ήταν πάντα εκεί." } },
            { "madeIt1", new[] { "{0} made it out!", "{0}: σώθηκε!" } },
            { "madeIt2", new[] { "{0} made it out!", "Σώθηκαν {0}!" } },
            { "winWhy", new[] { "{0} wears the crown. Brought to the camp: {1}.", "Το στέμμα: {0}. Έφερε στην κατασκήνωση: {1}." } },
            { "swam", new[] { "Swam home in a life jacket: {0}", "Κολύμπησαν με σωσίβιο: {0}" } },
            { "end.NoRaft", new[] { "Nobody built a raft", "Δεν έγινε ποτέ σχεδία" } }, { "end.Broke", new[] { "The storm broke the raft", "Η μπόρα διέλυσε τη σχεδία" } }, { "end.Empty", new[] { "The raft left without you", "Η σχεδία έφυγε μόνη της" } }, { "end.Stolen", new[] { "Most of you stole the raft: {0}.", "Οι περισσότεροι έκλεψαν τη σχεδία: {0}." } }, { "end.Thieves", new[] { "Left earlier on a stolen raft: {0}.", "Έφυγαν πριν με κλεμμένη σχεδία: {0}." } },
            { "menu", new[] { "Menu", "Μενού" } }, { "carryOn", new[] { "Keep playing", "Συνέχεια" } }, { "restart", new[] { "Restart", "Από την αρχή" } }, { "quitInfo", new[] { "Your game waits on the start page.", "Το παιχνίδι σε περιμένει στην αρχική σελίδα." } },
            // The newspaper at the end
            { "n.name", new[] { "The Island Times", "Τα Νέα του Νησιού" } }, { "n.no", new[] { "Special edition", "Έκτακτη έκδοση" } }, { "n.price", new[] { "Price: 1 coconut", "Τιμή: 1 καρύδα" } },
            { "n.All", new[] { "They are home!", "Γύρισαν σπίτι!" } }, { "n.Storm", new[] { "{0} of {1} escape the storm", "Σώθηκαν {0} από τους {1}" } }, { "n.Stolen", new[] { "Raft stolen in the night!", "Έκλεψαν τη σχεδία!" } }, { "n.Nobody", new[] { "Nobody came back", "Δεν γύρισε κανείς" } },
            { "n.sub", new[] { "{0} days, {1} fruits, 1 island. We tell every secret.", "{0} μέρες, {1} φρούτα, 1 νησί. Λέμε όλα τα μυστικά." } },
            { "n.photo", new[] { "The beach on the last day. Photo: a seagull", "Η παραλία την τελευταία μέρα. Φωτογραφία: ένας γλάρος" } },
            { "n.home", new[] { "HARBOUR. After {0} days, a tired crew came ashore this morning. Home at last: {1}.", "ΛΙΜΑΝΙ. Μετά από {0} μέρες, ένα κουρασμένο πλήρωμα βγήκε σήμερα στη στεριά. Στο σπίτι: {1}." } },
            { "n.none", new[] { "HARBOUR. After {0} days the search is over. The boats found footprints, a fireplace and no fruit.", "ΛΙΜΑΝΙ. Μετά από {0} μέρες η έρευνα τελείωσε. Βρέθηκαν πατημασιές, στάχτες και κανένα φρούτο." } },
            { "n.lost", new[] { "Families still ask about: {0}.", "Οι οικογένειες ρωτούν ακόμα για: {0}." } },
            { "n.dead", new[] { "In loving memory: {0}.", "Εις μνήμην: {0}." } },
            { "n.count", new[] { "In numbers", "Με αριθμούς" } }, { "n.secrets", new[] { "Secrets: {0}", "Μυστικά: {0}" } },
            { "n.best", new[] { "Hero of the island", "Ήρωας του νησιού" } },
            { "n.ad1", new[] { "Lost", "Χάθηκε" } }, { "n.ad1b", new[] { "1 toilet brush. Slightly used.", "1 βουρτσάκι τουαλέτας. Λίγο μεταχειρισμένο." } }, { "n.ad2", new[] { "Weather", "Καιρός" } }, { "n.ad2b", new[] { "Storm. Later, more storm.", "Μπόρα. Αργότερα, κι άλλη μπόρα." } },
            { "islandWins", new[] { "The island wins", "Νίκησε το νησί" } },
            { "stats", new[] { "Food {0}, water {1}, wood {2}", "Φαγητό {0}, νερό {1}, ξύλα {2}" } },
            { "again", new[] { "Play again", "Ξανά" } }, { "change", new[] { "Change players", "Άλλοι παίκτες" } },

            // Items: name, then what it does
            { "item.Food", new[] { "1 food", "1 φαγητό" } }, { "item.Water", new[] { "1 water", "1 νερό" } },
            { "item.Tin", new[] { "Tinned beans", "Κονσέρβα φασόλια" } }, { "info.Tin", new[] { "1 hidden food. Saves you when food runs out.", "1 κρυφό φαγητό. Σε σώζει όταν τελειώσει το φαγητό." } },
            { "item.Bottle", new[] { "Sealed bottle", "Σφραγισμένο μπουκάλι" } }, { "info.Bottle", new[] { "1 hidden water. Saves you when water runs out.", "1 κρυφό νερό. Σε σώζει όταν τελειώσει το νερό." } },
            { "item.Planks", new[] { "Planks", "Σανίδες" } }, { "info.Planks", new[] { "3 wood for the raft.", "3 ξύλα για τη σχεδία." } },
            { "item.Crab", new[] { "Crab", "Καβούρι" } }, { "info.Crab", new[] { "Hide it in somebody's bed. They get pinched and miss tomorrow. Nobody learns who did it.", "Κρύψ' το στο κρεβάτι κάποιου. Τσιμπιέται και δεν παίζει αύριο. Κανείς δεν μαθαίνει ποιος το έκανε." } },
            { "item.Spy", new[] { "Spyglass", "Κιάλι" } }, { "info.Spy", new[] { "Look inside one bag.", "Κοίτα μέσα σε μία τσάντα." } },
            { "item.Hook", new[] { "Fishing hook", "Αγκίστρι" } }, { "info.Hook", new[] { "Steal one thing from a bag.", "Κλέψε ένα πράγμα από μία τσάντα." } },
            { "item.Baro", new[] { "Barometer", "Βαρόμετρο" } }, { "info.Baro", new[] { "Shows the days until the storm.", "Δείχνει σε πόσες μέρες έρχεται η μπόρα." } },
            { "item.Jacket", new[] { "Life jacket", "Σωσίβιο" } }, { "info.Jacket", new[] { "Gets you home without a raft seat.", "Σε πάει σπίτι χωρίς θέση στη σχεδία." } },
            { "item.Bat", new[] { "Baseball bat", "Ρόπαλο" } }, { "info.Bat", new[] { "In a fight after betrayals, the only bat wins.", "Αν η προδοσία γίνει καβγάς, το μοναδικό ρόπαλο κερδίζει." } },
            { "item.Gun", new[] { "Gun", "Πιστόλι" } }, { "info.Gun", new[] { "Loaded. Shoots a fruit at once and takes its bag. Everyone hears it.", "Γεμάτο. Πυροβολεί αμέσως ένα φρούτο και παίρνει την τσάντα του. Το ακούνε όλοι." } },
            { "info.GunEmpty", new[] { "Empty. Get a bullet from the wreck or a trade.", "Άδειο. Βρες σφαίρα στο ναυάγιο ή με ανταλλαγή." } },
            { "item.Bullet", new[] { "Bullet", "Σφαίρα" } }, { "info.Bullet", new[] { "1 shot. Useless without a gun.", "1 βολή. Άχρηστη χωρίς πιστόλι." } },
            { "item.Pan", new[] { "Frying pan", "Τηγάνι" } }, { "info.Pan", new[] { "Stops 1 bullet by itself.", "Σταματάει 1 σφαίρα από μόνο του." } },
            { "item.Keys", new[] { "Porsche keys", "Κλειδιά Porsche" } }, { "info.Keys", new[] { "Useless. The Porsche is parked at home.", "Άχρηστα. Η Porsche είναι στο σπίτι." } },
            { "item.Ticket", new[] { "Winning lottery ticket", "Τυχερό λαχείο" } }, { "info.Ticket", new[] { "Useless. The shop is 900 km away.", "Άχρηστο. Το πρακτορείο είναι 900 χλμ. μακριά." } },
            { "item.Brush", new[] { "Toilet brush", "Βουρτσάκι τουαλέτας" } }, { "info.Brush", new[] { "Useless. Also used.", "Άχρηστο. Και μεταχειρισμένο." } },
            { "item.Pants", new[] { "Old underpants", "Παλιό σώβρακο" } }, { "info.Pants", new[] { "Useless. Not even yours.", "Άχρηστο. Ούτε καν δικό σου." } }
        };

        /// <summary>One card for each rule: pictures with signs between them, a title and one line. The words are in English and Greek.</summary>
        public static readonly (string[] art, string[] title, string[] line)[] Rules =
        {
            (new[] { "icon_fish", "icon_water", "icon_wood", "icon_wreck" }, new[] { "One secret job", "Μία κρυφή δουλειά" }, new[] { "Find 1 thing, then pick 1 job a day.", "Βρες 1 πράγμα, μετά διάλεξε 1 δουλειά." }),
            (new[] { "icon_fish", "+", "icon_water" }, new[] { "Eat every night", "Κάθε νύχτα" }, new[] { "1 of each. From a catch of 2 you may hide 1.", "1 από το καθένα. Από 2 και πάνω, κρύβεις 1." }),
            (new[] { "fruit_0_ok", "?", "fruit_5_sly" }, new[] { "Too little? Choose!", "Δεν φτάνουν;" }, new[] { "Share: all go hungry. Betray: one is dinner. Too many betray: all spills.", "Μοιράζεσαι: πεινάτε όλοι. Προδίδεις: ένας βραδινό. Πολλοί προδότες: χύνονται όλα." }),
            (new[] { "fruit_1_hungry", "+", "icon_snake" }, new[] { "Hungry is deadly", "Η πείνα σκοτώνει" }, new[] { "2 hungry nights in a row kill. So do hunger and a snake bite.", "2 νύχτες πείνας στη σειρά σκοτώνουν. Το ίδιο πείνα και φίδι μαζί." }),
            (new[] { "7", "icon_wood", "=", "icon_steal" }, new[] { "Build the raft", "Φτιάξτε σχεδία" }, new[] { "A seat, food and water for all: sail home!", "Θέση, φαγητό και νερό για όλους: σπίτι!" }),
            (new[] { "icon_storm", "5", "6", "7" }, new[] { "Storm on day 5 to 7", "Μπόρα: μέρα 5 ως 7" }, new[] { "The raft leaves with whoever fits.", "Η σχεδία φεύγει με όσους χωράνε." }),
            (new[] { "fruit_1_sly", "=", "icon_steal" }, new[] { "Steal the raft", "Κλέψε τη σχεδία" }, new[] { "From day 3. 1 thief per seat, if nobody watches.", "Από τη μέρα 3. Ένας κλέφτης ανά θέση, αν δεν φυλάει κανείς." }),
            (new[] { "box", "?", "box" }, new[] { "Trade boxes", "Ανταλλαγή" }, new[] { "Once a turn. You may lie about yours.", "Μία σε κάθε σειρά. Μπορείς να πεις ψέματα." })
        };
    }
}
