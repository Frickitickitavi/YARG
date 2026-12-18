using System.Collections.Generic;
using YARG.Core.Input;
using YARG.Helpers;

namespace YARG.Input.Bindings
{
    public static partial class ReusableBindingSetTemplates
    {
        private const string GROUP_GLOBAL_KEYS = "GlobalKeys";
        private const string GROUP_5L_KEYS = "FiveLaneKeys";
        private const string GROUP_PRO_KEYS = "ProKeys";

        private static List<string> KEYS_GROUPINGS = new()
        {
            GROUP_GLOBAL_KEYS,
            GROUP_5L_KEYS,
            GROUP_PRO_KEYS,
        };

        private static Dictionary<string, InputActionInfo> KEYS_BINDINGS = new()
        {
            { ActionStrings.KEYS_PRO_KEY_1,        new(ActionStrings.KEYS_PRO_KEY_1,          BindingType.Button,           (int)ProKeysAction.Key1,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_2,        new(ActionStrings.KEYS_PRO_KEY_2,          BindingType.Button,           (int)ProKeysAction.Key2,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_3,        new(ActionStrings.KEYS_PRO_KEY_3,          BindingType.Button,           (int)ProKeysAction.Key3,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_4,        new(ActionStrings.KEYS_PRO_KEY_4,          BindingType.Button,           (int)ProKeysAction.Key4,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_5,        new(ActionStrings.KEYS_PRO_KEY_5,          BindingType.Button,           (int)ProKeysAction.Key5,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_6,        new(ActionStrings.KEYS_PRO_KEY_6,          BindingType.Button,           (int)ProKeysAction.Key6,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_7,        new(ActionStrings.KEYS_PRO_KEY_7,          BindingType.Button,           (int)ProKeysAction.Key7,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_8,        new(ActionStrings.KEYS_PRO_KEY_8,          BindingType.Button,           (int)ProKeysAction.Key8,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_9,        new(ActionStrings.KEYS_PRO_KEY_9,          BindingType.Button,           (int)ProKeysAction.Key9,            grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_10,       new(ActionStrings.KEYS_PRO_KEY_10,         BindingType.Button,           (int)ProKeysAction.Key10,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_11,       new(ActionStrings.KEYS_PRO_KEY_11,         BindingType.Button,           (int)ProKeysAction.Key11,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_12,       new(ActionStrings.KEYS_PRO_KEY_12,         BindingType.Button,           (int)ProKeysAction.Key12,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_13,       new(ActionStrings.KEYS_PRO_KEY_13,         BindingType.Button,           (int)ProKeysAction.Key13,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_14,       new(ActionStrings.KEYS_PRO_KEY_14,         BindingType.Button,           (int)ProKeysAction.Key14,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_15,       new(ActionStrings.KEYS_PRO_KEY_15,         BindingType.Button,           (int)ProKeysAction.Key15,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_16,       new(ActionStrings.KEYS_PRO_KEY_16,         BindingType.Button,           (int)ProKeysAction.Key16,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_17,       new(ActionStrings.KEYS_PRO_KEY_17,         BindingType.Button,           (int)ProKeysAction.Key17,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_18,       new(ActionStrings.KEYS_PRO_KEY_18,         BindingType.Button,           (int)ProKeysAction.Key18,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_19,       new(ActionStrings.KEYS_PRO_KEY_19,         BindingType.Button,           (int)ProKeysAction.Key19,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_20,       new(ActionStrings.KEYS_PRO_KEY_20,         BindingType.Button,           (int)ProKeysAction.Key20,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_21,       new(ActionStrings.KEYS_PRO_KEY_21,         BindingType.Button,           (int)ProKeysAction.Key21,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_22,       new(ActionStrings.KEYS_PRO_KEY_22,         BindingType.Button,           (int)ProKeysAction.Key22,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_23,       new(ActionStrings.KEYS_PRO_KEY_23,         BindingType.Button,           (int)ProKeysAction.Key23,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_24,       new(ActionStrings.KEYS_PRO_KEY_24,         BindingType.Button,           (int)ProKeysAction.Key24,           grouping: GROUP_PRO_KEYS) },
            { ActionStrings.KEYS_PRO_KEY_25,       new(ActionStrings.KEYS_PRO_KEY_25,         BindingType.Button,           (int)ProKeysAction.Key25,           grouping: GROUP_PRO_KEYS) },

            { ActionStrings.KEYS_FIVE_LANE_OPEN,   new(ActionStrings.KEYS_FIVE_LANE_OPEN,     BindingType.Retrigger,        (int)ProKeysAction.OpenNote,        grouping: GROUP_5L_KEYS) },
            { ActionStrings.KEYS_FIVE_LANE_GREEN,  new(ActionStrings.KEYS_FIVE_LANE_GREEN,    BindingType.Retrigger,        (int)ProKeysAction.GreenKey,        grouping: GROUP_5L_KEYS) },
            { ActionStrings.KEYS_FIVE_LANE_RED,    new(ActionStrings.KEYS_FIVE_LANE_RED,      BindingType.Retrigger,        (int)ProKeysAction.RedKey,          grouping: GROUP_5L_KEYS) },
            { ActionStrings.KEYS_FIVE_LANE_YELLOW, new(ActionStrings.KEYS_FIVE_LANE_YELLOW,   BindingType.Retrigger,        (int)ProKeysAction.YellowKey ,      grouping: GROUP_5L_KEYS) },
            { ActionStrings.KEYS_FIVE_LANE_BLUE,   new(ActionStrings.KEYS_FIVE_LANE_BLUE,     BindingType.Retrigger,        (int)ProKeysAction.BlueKey,         grouping: GROUP_5L_KEYS) },
            { ActionStrings.KEYS_FIVE_LANE_ORANGE, new(ActionStrings.KEYS_FIVE_LANE_ORANGE,   BindingType.Retrigger,        (int)ProKeysAction.OrangeKey,       grouping: GROUP_5L_KEYS) },

            { ActionStrings.KEYS_STAR_POWER,       new(ActionStrings.KEYS_STAR_POWER,         BindingType.Button,           (int)ProKeysAction.StarPower,       grouping: GROUP_GLOBAL_KEYS ) },
            { ActionStrings.KEYS_TOUCH_EFFECTS,    new(ActionStrings.KEYS_TOUCH_EFFECTS,      BindingType.Axis,             (int)ProKeysAction.TouchEffects,    grouping: GROUP_GLOBAL_KEYS ) },
        };

        public static ReusableBindingSetTemplate KEYS = new(KEYS_BINDINGS, KEYS_GROUPINGS);
    }
}