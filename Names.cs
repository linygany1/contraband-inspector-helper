using System.Collections.Generic;
using Place = ContrabandDetailedPlacement.Placement;

namespace InspectorHelper
{
    internal static class Names
    {
        public static string T(string en, string ru) => Plugin.Language.Value == Lang.Russian ? ru : en;

        public static string Type(Contraband.ContrabandType t) => t switch
        {
            Contraband.ContrabandType.cash => T("Cash", "Деньги"),
            Contraband.ContrabandType.alcohol => T("Alcohol", "Алкоголь"),
            Contraband.ContrabandType.tobacco => T("Tobacco", "Табак"),
            Contraband.ContrabandType.drugs => T("Drugs", "Наркотики"),
            Contraband.ContrabandType.weapons => T("Weapons", "Оружие"),
            Contraband.ContrabandType.people => T("People", "Люди"),
            _ => T("Contraband", "Контрабанда")
        };

        public static string Zone(Contraband.Placement p) => p switch
        {
            Contraband.Placement.cabin => T("cabin", "салон"),
            Contraband.Placement.tires => T("tires", "колёса"),
            Contraband.Placement.body => T("body", "кузов"),
            Contraband.Placement.sacks => T("sacks", "мешки"),
            Contraband.Placement.barrels => T("barrels", "бочки"),
            Contraband.Placement.crates => T("crates", "ящики"),
            _ => T("cargo", "груз")
        };

        static readonly Dictionary<Place, (string En, string Ru)> P = new()
        {
            [Place.RearSeatCushion] = ("rear seat cushion", "сиденье заднего ряда"), [Place.RearSeatBackrest] = ("rear seat backrest", "спинка заднего ряда"),
            [Place.PassengerSeatCushion] = ("passenger seat cushion", "сиденье пассажира"), [Place.PassengerSeatBackrest] = ("passenger seat backrest", "спинка пассажира"),
            [Place.DriverSeatCushion] = ("driver seat cushion", "сиденье водителя"), [Place.DriverSeatBackrest] = ("driver seat backrest", "спинка водителя"),
            [Place.TrunkBottom] = ("trunk floor", "дно багажника"), [Place.Trunk] = ("trunk", "багажник"),
            [Place.FrontBumper] = ("front bumper", "передний бампер"), [Place.RearBumper] = ("rear bumper", "задний бампер"), [Place.Headliner] = ("headliner", "обшивка потолка"),
            [Place.LeftFrontTire] = ("front left tire", "левое переднее колесо"), [Place.LeftBackTire] = ("rear left tire", "левое заднее колесо"),
            [Place.RightFrontTire] = ("front right tire", "правое переднее колесо"), [Place.RightBackTire] = ("rear right tire", "правое заднее колесо"),
            [Place.LeftMiddleTire] = ("middle left tire", "левое среднее колесо"), [Place.RightMiddleTire] = ("middle right tire", "правое среднее колесо"),
            [Place.SpareWheel] = ("spare wheel", "запаска"), [Place.Engine] = ("engine", "двигатель"), [Place.EngineAirFilter] = ("air filter", "воздушный фильтр"),
            [Place.UnderDashboard] = ("under the dashboard", "под приборной панелью"), [Place.BetweenFrontSeats] = ("between the front seats", "между передними сиденьями"),
            [Place.UnderDriverSeat] = ("under the driver seat", "под сиденьем водителя"), [Place.UnderPassengerSeat] = ("under the passenger seat", "под сиденьем пассажира"),
            [Place.UnderRearSeat] = ("under the rear seat", "под задним сиденьем"), [Place.BehindRearSeat] = ("behind the rear seat", "за задним сиденьем"),
            [Place.BehindDriverSeat] = ("behind the driver seat", "за сиденьем водителя"), [Place.BehindPassengerSeat] = ("behind the passenger seat", "за сиденьем пассажира"),
            [Place.LeftSideRearSeat] = ("left of the rear seat", "слева от заднего сиденья"), [Place.RightSideRearSeat] = ("right of the rear seat", "справа от заднего сиденья"),
            [Place.LeftFrontBodywork] = ("front left bodywork", "кузов слева спереди"), [Place.LeftBackBodywork] = ("rear left bodywork", "кузов слева сзади"),
            [Place.RightFrontBodywork] = ("front right bodywork", "кузов справа спереди"), [Place.RightBackBodywork] = ("rear right bodywork", "кузов справа сзади"),
            [Place.Glovebox] = ("glovebox", "бардачок"), [Place.PassengerSeatHeadrest] = ("passenger headrest", "подголовник пассажира"),
            [Place.DriverSeatHeadrest] = ("driver headrest", "подголовник водителя"), [Place.SunVisor] = ("sun visor", "солнцезащитный козырёк"),
            [Place.FrontGrill] = ("front grill", "решётка радиатора"), [Place.FuelTank] = ("fuel tank", "топливный бак"), [Place.AirTank] = ("air tank", "воздушный баллон"),
            [Place.Accumulator] = ("battery", "аккумулятор"), [Place.OutsideContainer] = ("outside container", "наружный ящик"),
            [Place.Chicken] = ("chicken", "курица"), [Place.Cow] = ("cow", "корова"), [Place.Goat] = ("goat", "коза"), [Place.Pig] = ("pig", "свинья"),
            [Place.GasRange] = ("gas range", "газовая плита"), [Place.Refrigerator] = ("refrigerator", "холодильник"), [Place.Washer] = ("washing machine", "стиральная машина"),
            [Place.Toilet] = ("toilet", "унитаз"), [Place.Warbrobe] = ("wardrobe", "шкаф"), [Place.HayBale] = ("hay bale", "тюк сена"), [Place.Luggage] = ("luggage", "чемодан"),
            [Place.MetalBarrel] = ("metal barrel", "металлическая бочка"), [Place.WoodenBarrel] = ("wooden barrel", "деревянная бочка"),
            [Place.WoodenCrate] = ("wooden crate", "деревянный ящик"), [Place.MetalBox] = ("metal box", "металлический ящик"),
            [Place.Mound] = ("mound", "насыпь"), [Place.Sack] = ("sack", "мешок"),
        };
        public static string Spot(Place p, Contraband.Placement zone) => P.TryGetValue(p, out var s) ? T(s.En, s.Ru) : Zone(zone);

        public static string Paper(PaperMistakeEntry.Type t) => t switch
        {
            PaperMistakeEntry.Type.NameSurname => T("Name and surname", "Имя и фамилия"),
            PaperMistakeEntry.Type.Stamp => T("Stamp", "Печать"),
            PaperMistakeEntry.Type.PaperColor => T("Paper color", "Цвет бумаги"),
            PaperMistakeEntry.Type.Photo => T("Photo", "Фотография"),
            PaperMistakeEntry.Type.ExpirationDate => T("Expiration date", "Срок действия"),
            PaperMistakeEntry.Type.PassportNumber => T("Passport number", "Номер паспорта"),
            PaperMistakeEntry.Type.VehicleID => T("Vehicle ID", "Номер машины"),
            PaperMistakeEntry.Type.VehicleType => T("Vehicle type", "Тип машины"),
            PaperMistakeEntry.Type.Cargo => T("Cargo", "Груз"),
            PaperMistakeEntry.Type.VehicleWeight => T("Overweight", "Перевес"),
            _ => T("Daily restriction broken", "Нарушено правило дня")
        };

        public static string Part(FaultyPart.Type t) => t switch
        {
            FaultyPart.Type.Window => T("Window", "Окно"), FaultyPart.Type.Wheel => T("Wheel", "Колесо"), FaultyPart.Type.Bumper => T("Bumper", "Бампер"),
            FaultyPart.Type.Mirror => T("Mirror", "Зеркало"), FaultyPart.Type.Lamp => T("Lamp", "Фара"), FaultyPart.Type.Door => T("Door", "Дверь"),
            FaultyPart.Type.Flap => T("Flap", "Крышка"), FaultyPart.Type.Bodywork => T("Bodywork", "Кузов"), FaultyPart.Type.Light => T("Light", "Фонарь"),
            _ => t.ToString()
        };

        public static string Faction(FractionType f) => f switch
        {
            FractionType.Police => T("Police", "Полиция"), FractionType.Civilian => T("Civilian", "Гражданский"), FractionType.Criminal => T("Bandit", "Бандит"),
            FractionType.Serpent => T("Serpents", "Змеи"), FractionType.Deserter => T("Deserter", "Дезертир"), _ => f.ToString()
        };
    }
}
