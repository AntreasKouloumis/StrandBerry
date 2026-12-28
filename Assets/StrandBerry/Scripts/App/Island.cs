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
        const float StepX = .0719f, StepY = .0208f, RowX = .1642f, RowY = .1235f, DeckY = .6276f, Gap = .7f;
        // The mast stands at the back edge of a seat in the back row, so it hides no seat.
        const float MastX = -.061f, MastY = -.046f, MastSize = .66f;

        /// <summary>mode is day, dusk or storm. total is the number of seats that are planned.</summary>
        public Island(string mode, int wood, int total, IList<(int fruit, string mood)> beach, IList<(int fruit, string mood)> crew = null)
        {
            pickingMode = PickingMode.Ignore;
            this.Class("island");
            this.PictureAt("island_" + mode, 0, 0, Width, Height);
            Raft(wood, Mathf.Clamp(Mathf.Max(total, wood / Balance.SeatWood, crew == null ? 0 : crew.Count), 1, Balance.Fruits), crew);
            Beach(beach);
        }

        void Raft(int wood, int seats, IList<(int fruit, string mood)> crew)
        {
            int pairs = (seats + 1) / 2, finished = Mathf.Min(seats, wood / Balance.SeatWood);
            float built = wood * LogsPerSeat / (float)Balance.SeatWood, pair = LogsPerSeat + Gap, size = Mathf.Min(250, 268 / (pairs * pair * StepX + .34f));
            // Seats 0, 2, 4 and 6 are the back row, seats 1, 3, 5 and 7 the front row. log is 0, 1 or 2, and 1 is the middle of the seat.
            float Along(int seat, int log) { return (seat / 2 - (pairs - 1) / 2f) * pair + log - 1; }
            float Back(int seat) { return seat % 2 == 0 ? .5f : -.5f; }
            float X(int seat, int log = 1) { return 262 + (Along(seat, log) * StepX - Back(seat) * RowX) * size; }
            float Y(int seat, int log = 1) { return 164 - (Along(seat, log) * StepY + Back(seat) * RowY) * size; }
            void Piece(VisualElement on, string art, int seat, int log, float alpha)
            {
                on.PictureAt(art, X(seat, log) - size / 2, Y(seat, log) - size * DeckY, size, size).style.opacity = alpha;
            }

            // Far things first, so the near ones cover them.
            var order = Enumerable.Range(0, seats).OrderBy(s => s % 2).ThenByDescending(s => s).ToList();
            var plan = this.Box("at");                  // The seats that are still missing, as pale squares.
            var raft = this.Box("at").Bob(0, 2.5f);
            foreach (int seat in order)
            {
                if (seat >= finished) Piece(plan, "raft_plan", seat, 1, .28f);
                for (int log = LogsPerSeat - 1; log >= 0; log--)
                {
                    float done = Mathf.Clamp01(built - seat * LogsPerSeat - log);
                    if (done > 0) Piece(raft, "raft_log", seat, log, done < 1 ? .6f : 1);
                }
            }
            if (finished > 0)
            {
                int seat = (finished - 1) / 4 * 2;
                float m = size * MastSize;
                raft.PictureAt("raft_mast", X(seat) + MastX * size - m / 2, Y(seat) + MastY * size - DeckY * m, m, m);
            }
            foreach (int seat in order)
            {
                if (crew != null && seat < crew.Count)
                {
                    float z = size * .22f;
                    raft.PictureAt("fruit_" + crew[seat].fruit + "_" + crew[seat].mood, X(seat) - z / 2, Y(seat) - z * 1.117f + 9, z, z * 1.117f);
                }
                else if (seat < finished)
                {
                    float d = size * .11f;
                    var e = raft.PictureAt("spot", X(seat) - d / 2, Y(seat) - d / 2, d, d);
                    e.style.justifyContent = Justify.Center;
                    e.Text((seat + 1).ToString(), "b spotNumber").style.fontSize = d * .66f;
                }
            }
        }

        void Beach(IList<(int fruit, string mood)> l)
        {
            float z = l.Count > 6 ? 62 : 74;
            for (int i = 0; i < l.Count; i++)
            {
                float x = 205 + (i - (l.Count - 1) / 2f) * Mathf.Min(68, 350f / l.Count), y = 288 - z * 1.117f;
                this.PictureAt("shade", x - z * .42f, y + z * 1.03f, z * .84f, z * .17f);
                this.PictureAt("fruit_" + l[i].fruit + "_" + l[i].mood, x - z / 2, y, z, z * 1.117f).Bob(i * .8f);
            }
        }
    }
}
