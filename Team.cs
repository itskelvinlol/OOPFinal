using System.Collections.Generic;

namespace OOPFinal {
    public class Team {
        public string City { get; }
        public string Name { get; }
        public string Abbreviation { get; }
        public string QB { get; }
        public string RB { get; }
        public string WR1 { get; }
        public string WR2 { get; }
        public string TE { get; }
        public string Kicker { get; }
        public string FullName => $"{City} {Name}";

        public Team(string city, string name, string abbreviation, string qb, string rb, string wr1, string wr2, string te, string kicker) {
            City = city;
            Name = name;
            Abbreviation = abbreviation;
            QB = string.IsNullOrWhiteSpace(qb) ? "the quarterback" : qb;
            RB = string.IsNullOrWhiteSpace(rb) ? "the running back" : rb;
            WR1 = string.IsNullOrWhiteSpace(wr1) ? "the wide receiver" : wr1;
            WR2 = string.IsNullOrWhiteSpace(wr2) ? "the slot receiver" : wr2;
            TE = string.IsNullOrWhiteSpace(te) ? "the tight end" : te;
            Kicker = string.IsNullOrWhiteSpace(kicker) ? "the kicker" : kicker;
        }

        public static List<Team> GetAllTeams() => new List<Team> {
            //NFC North
            new Team("Minnesota", "Vikings", "MIN", "Kirk Cousins", "Aaron Jones", "Justin Jefferson", "Jordan Addison", "TJ Hockenson", "Will Reichard"),
            new Team("Chicago", "Bears", "CHI", "Caleb Williams", "", "", "", "", ""),
            new Team("Detroit", "Lions", "DET", "Jared Goff", "", "", "", "", ""),
            new Team("Green Bay", "Packers", "GB", "Jordan Love", "", "", "", "", "Trey Smack"),
            
            //NFC South
            new Team("Carolina", "Panthers", "CAR", "Bryce Young", "", "", "", "", ""),
            new Team("Tampa Bay", "Buccaneers", "TB", "", "", "", "", "", ""),
            new Team("New Orleans", "Saints", "NO", "", "", "", "", "", ""),
            new Team("Atlanta", "Falcons", "ATL", "", "", "", "", "", ""),
            
            //NFC East
            new Team("New York", "Giants", "NYG", "J.J. McCarthy", "", "", "", "", ""),
            new Team("Washington", "Commanders", "WAS", "", "", "", "", "", ""),
            new Team("Philadelphia", "Eagles", "PHI", "", "", "", "", "", ""),
            new Team("Dallas", "Cowboys", "DAL", "Dak Prescott", "", "", "", "", ""),
            
            //NFC West
            new Team("San Francisco", "49ers", "SF", "Brock Purdy", "", "", "", "", ""),
            new Team("Seattle", "Seahawks", "SEA", "Sam Darnold", "", "", "", "", ""),
            new Team("Los Angeles", "Rams", "LAR", "", "", "", "", "", ""),
            new Team("Arizona", "Cardinals", "ARI", "", "", "", "", "", ""),
            // new Team("Minnesota", Vikings", "MIN", QB1, RB1, WR1, WR2, TE, Kicker)

            //AFC North
            new Team("Pittsburgh", "Steelers", "PIT", "", "", "", "", "", ""),
            new Team("Cleveland", "Browns", "CLE", "", "", "", "", "", ""),
            new Team("Baltimore", "Ravens", "BAL", "", "", "", "", "", ""),
            new Team("Cincinnati", "Bengals", "CIN", "", "", "", "", "", ""),
            
            //AFC South
            new Team("Houston", "Texans", "HOU", "CJ Stroud", "", "", "", "", ""),
            new Team("Indianapolis", "Colts", "IND", "", "", "", "", "", ""),
            new Team("Jacksonville", "Jaguars", "JAX", "", "", "", "", "", ""),
            new Team("Tennessee", "Titans", "TEN", "", "", "", "", "", ""),
            
            //AFC East
            new Team("New England", "Patriots", "NE", "", "", "", "", "", ""),
            new Team("Buffalo", "Bills", "BUF", "Jared Allen", "", "", "", "", ""),
            new Team("Miami", "Dolphins", "MIA", "", "", "", "", "", ""),
            new Team("New York", "Jets", "NYJ", "", "", "", "", "", ""),
            
            //AFC West
            new Team("Denver", "Broncos", "DEN", "Bo Nix", "", "", "", "", ""),
            new Team("Kansas City", "Chiefs", "KC", "Patrick Mahomes", "", "", "", "", ""),
            new Team("Los Angeles", "Chargers", "LAC", "Matthew Stafford", "", "", "", "", ""),
            new Team("Las Vegas", "Raiders", "LV", "Fernando Mendoza", "", "", "", "", "")
            // new Team("Minnesota", Vikings", "MIN", QB1, RB1, WR1, WR2, TE, Kicker)
        };
    }
}