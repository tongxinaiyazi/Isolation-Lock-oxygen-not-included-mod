namespace IsolationLockMod
{
    public static class STRINGS
    {
        public static class BUILDINGS
        {
            public static class PREFABS
            {
                public static class ISOLATIONLOCKBUILDING
                {
                    public static LocString NAME = global::STRINGS.UI.FormatAsLink("Isolation Lock", IsolationLockConfig.Id);
                    public static LocString DESC = "A visible boundary that reserves a cell from Duplicant access.";
                    public static LocString EFFECT = "Immediately places a zero-cost one-cell exclusion zone. Duplicants and Bionic Duplicants cannot enter or work inside it, while machines, critters, conduits and simulation continue normally.";
                }
            }
        }

        public static class UI
        {
            public static class USERMENUACTIONS
            {
                public static class REMOVEISOLATIONLOCK
                {
                    public static LocString NAME = "Remove Isolation Lock";
                    public static LocString TOOLTIP = "Instantly remove this Isolation Lock";
                }
            }

            public static class TOOLS
            {
                public static class FILTERLAYERS
                {
                    public static LocString ISOLATIONLOCK = "Isolation Lock";
                }
            }
        }
    }
}
