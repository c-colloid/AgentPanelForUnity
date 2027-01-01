using System;
using Colloid.AgentPanel.UI;

namespace Colloid.AgentPanel.Integration
{
    /// <summary>
    /// Reads the error Claude Code answers a set_permission_mode "auto"
    /// with. The wordings are the CLI's own (2.1.358); one it does not
    /// know is passed on as it came, so the user always sees the reason.
    /// </summary>
    internal static class AutoModeRefusal
    {
        private const string Prefix = "Cannot set permission mode to auto:";

        /// <summary>True when the CLI gave no decision, so asking again makes sense.</summary>
        internal static bool IsUndecided(string error)
        {
            return Has(error, "not known yet") || Has(error, "timed out");
        }

        internal static string Describe(string error, string model, UiStrings strings)
        {
            if (Has(error, "fast mode"))
            {
                return strings.HubAutoModeReasonFastMode;
            }
            if (Has(error, "disabled by settings"))
            {
                return strings.HubAutoModeReasonSettings;
            }
            if (Has(error, "for your plan"))
            {
                return strings.HubAutoModeReasonPlan;
            }
            if (Has(error, "for this model") && !string.IsNullOrEmpty(model))
            {
                return string.Format(strings.HubAutoModeReasonModelFmt, model);
            }
            string text = (error ?? string.Empty).Trim();
            if (text.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
            {
                text = text.Substring(Prefix.Length).Trim();
            }
            return string.Format(strings.HubAutoModeReasonOtherFmt, text.Length == 0 ? "-" : text);
        }

        private static bool Has(string error, string part)
        {
            return error != null && error.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
