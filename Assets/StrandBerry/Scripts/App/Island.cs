using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>
    /// The picture of the island, 400 x 320 units: a flat backdrop, the raft at an angle on the water and the fruits in front.
    /// The raft is put together from one picture of a log. Three logs are one square seat. Seats stand in pairs, one behind the other, and each new pair goes on the right.
    /// </summary>
    public sealed class Island : VisualElement
    {
        public const float Width = 400, Height = 320;
        const int LogsPerSeat = 3;
        // From ArtSource/raft.py, as parts of the picture size: the way to the next log, the way to the row behind, and where the deck is.
        const float StepX = .0719f, StepY = .0208f, RowX = .1642f, RowY = .1235f, DeckY = .6276f, Gap = .7f, WaterY = .072f;
        // The mast stands at the back edge of a seat in the back row, so it hides no seat.
        const float MastX = -.061f, MastY = -.046f, MastSize = .66f;

        /// <summary>The raft with everything on it, for the last picture. Null when no log was found.</summary>
        public VisualElement Ship { get; private set; }
        /// <summary>The logs and the mast.</summary>
        public readonly List<VisualElement> Pieces = new List<VisualElement>();

        /// <summary>mode is day, dusk or storm. total is the number of seats that are planned.</summary>
        public Island(string mode, int wood, int total, IList<(int fruit, string mood)> beach)
        {
            pickingMode = PickingMode.Ignore;
            this.Class("island");
            this.PictureAt("island_" + mode, 0, 0, Width, Height);
            Raft(wood, Mathf.Clamp(Mathf.Max(total, wood / Balance.SeatWood), 1, Balance.Fruits), null, new Vector2(262, 164), 268, 250, 0, -1);
            Beach(beach.Select(x => "fruit_" + x.fruit + "_" + x.mood).ToList());
        }

        /// <summary>The end of a game: the raft with its crew, without numbers, and the pictures of those who stay on the beach.</summary>
        public Island(string mode, int wood, IList<(int fruit, string mood)> crew, IList<string> beach)
        {
            pickingMode = PickingMode.Ignore;
            this.Class("island");
            this.PictureAt("island_" + mode, 0, 0, Width, Height);
            Beach(beach, mode == "wins" || beach.Count > 6 ? 185 : 205);
            if (wood > 0) Raft(wood, Mathf.Clamp(wood / Balance.SeatWood, 1, Balance.Fruits), crew, new Vector2(262, 164), 268, 250, .27f, -1);
        }

        /// <summary>A big raft on open water, just large enough for its crew. crowned is the place in the crew that wears the crown.</summary>
        public Island(IList<(int fruit, string mood)> crew, int crowned)
        {
            pickingMode = PickingMode.Ignore;
            this.Class("voyage");
            Raft(crew.Count * Balance.SeatWood, crew.Count, crew, new Vector2(crew.Count == 1 ? 230 : crew.Count == 3 || crew.Count == 5 ? 225 : 200, crew.Count == 1 ? 260 : 230), 384, 400, crew.Count > 4 ? .3f : .27f, crowned);
        }

        void Raft(int wood, int seats, IList<(int fruit, string mood)> crew, Vector2 middle, float width, float most, float fruitSize, int crowned)
        {
            int pairs = (seats + 1) / 2, finished = Mathf.Min(seats, wood / Balance.SeatWood);
            float built = wood * LogsPerSeat / (float)Balance.SeatWood, pair = LogsPerSeat + Gap, size = Mathf.Min(most, width / (pairs * pair * StepX + .34f));
            // Seats 0, 2, 4 and 6 are the back row, seats 1, 3, 5 and 7 the front row. log is 0, 1 or 2, and 1 is the middle of the seat.
            float Along(int seat, int log) { return (seat / 2 - (pairs - 1) / 2f) * pair + log - 1; }
            float Back(int seat) { return seat % 2 == 0 ? .5f : -.5f; }
            float X(int seat, int log = 1) { return middle.x + (Along(seat, log) * StepX - Back(seat) * RowX) * size; }
            float Y(int seat, int log = 1) { return middle.y - (Along(seat, log) * StepY + Back(seat) * RowY) * size; }
            VisualElement Piece(VisualElement on, string art, int seat, int log, float down = 0)
            {
                return on.PictureAt(art, X(seat, log) - size / 2, Y(seat, log) + (down - DeckY) * size, size, size);
            }

            // Far things first, so the near ones cover them.
            var order = Enumerable.Range(0, seats).OrderBy(s => s % 2).ThenByDescending(s => s).ToList();
            var plan = this.Box("at");                  // The seats that are still missing, as pale squares on the water, under the raft.
            Ship = this.Box("at");
            var raft = Ship.Box("at").Sway(0, 1.5f, 4, new TransformOrigin(middle.x, middle.y));
            foreach (int seat in order)
            {
                if (seat >= finished && crew == null) Piece(plan, "raft_plan", seat, 1, WaterY).style.opacity = .28f;
                for (int log = LogsPerSeat - 1; log >= 0; log--)
                {
                    // A started log is solid too. When it was see-through, the pale square below seemed to lie on top of it.
                    if (built > seat * LogsPerSeat + log) Pieces.Add(Piece(raft, "raft_log", seat, log));
                }
            }
            if (finished > 0)
            {
                int seat = (finished - 1) / 4 * 2;
                float m = size * MastSize;
                Pieces.Add(raft.PictureAt("raft_mast", X(seat) + MastX * size - m / 2, Y(seat) + MastY * size - DeckY * m, m, m));
            }
            foreach (int seat in order)
            {
                if (crew != null && seat < crew.Count)
                {
                    float z = size * fruitSize;
                    var e = raft.PictureAt("fruit_" + crew[seat].fruit + "_" + crew[seat].mood, X(seat) - z / 2, Y(seat) - z * 1.03f, z, z * 1.117f, 3);
                    if (seat == crowned) e.ElementAt(0).Picture("crown", "crown");
                }
                else if (seat < finished && crew == null)
                {
                    float d = size * .11f;
                    var e = raft.PictureAt("spot", X(seat) - d / 2, Y(seat) - d / 2, d, d);
                    e.style.justifyContent = Justify.Center;
                    e.Text((seat + 1).ToString(), "b spotNumber").style.fontSize = d * .66f;
                }
            }
        }

        void Beach(IList<string> l, float middle = 205)
        {
            float z = l.Count > 6 ? 62 : 74;
            for (int i = 0; i < l.Count; i++)
            {
                float x = middle + (i - (l.Count - 1) / 2f) * Mathf.Min(68, (middle < 200 ? 300f : 350f) / l.Count), y = 288 - z * 1.117f;
                this.PictureAt("shade", x - z * .42f, y + z * .955f, z * .84f, z * .17f);
                this.PictureAt(l[i], x - z / 2, y, z, z * 1.117f, 1.5f);      // A small lift, so the feet stay on the shadow.
            }
        }
    }
}
