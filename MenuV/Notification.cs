using GTA.Native;
using GTA.UI;
using System.Collections.Generic;
using System.Diagnostics;

namespace MenuV
{
    #region Error Templates
    /// <summary>
    /// List of error templates.
    /// </summary>
    public enum CommonErrors
    {
        NoVehicle,
        NeedToBeTheDriver,
        UnknownError,
        NotAllowed,
        InvalidModel,
        InvalidInput,
        InvalidSaveName,
        SaveNameAlreadyExists,
        CouldNotLoadSave,
        CouldNotLoad,
        PlayerNotFound,
        PedNotFound,
        WalkingStyleNotForMale,
        WalkingStyleNotForFemale,
        RightAlignedNotSupported,
    }

    /// <summary>
    /// Gets the formatted error message.
    /// </summary>
    public static class ErrorMessage
    {
        /// <summary>
        /// Returns the formatted error message for the specified error type.
        /// </summary>
        /// <param name="errorType">The error type.</param>
        /// <param name="placeholderValue">An optional string that will be replaced inside the error message (if applicable).</param>
        /// <returns>The error message.</returns>
        public static string Get(CommonErrors errorType, string placeholderValue = null)
        {
            string outputMessage = "";
            string placeholder = placeholderValue != null ? " " + placeholderValue : "";
            switch (errorType)
            {
                case CommonErrors.NeedToBeTheDriver:
                    outputMessage = "You need to be the driver of this vehicle.";
                    break;
                case CommonErrors.NoVehicle:
                    outputMessage = $"You need to be inside a vehicle{placeholder}.";
                    break;
                case CommonErrors.NotAllowed:
                    outputMessage = $"You are not allowed to{placeholder}, sorry.";
                    break;
                case CommonErrors.InvalidModel:
                    outputMessage = $"This model~r~{placeholder} ~s~could not be found, are you sure it's valid?";
                    break;
                case CommonErrors.InvalidInput:
                    outputMessage = $"The input~r~{placeholder} ~s~is invalid or you cancelled the action, please try again.";
                    break;
                case CommonErrors.InvalidSaveName:
                    outputMessage = $"Saving failed because the provided save name~r~{placeholder} ~s~is invalid.";
                    break;
                case CommonErrors.SaveNameAlreadyExists:
                    outputMessage = $"Saving failed because the provided save name~r~{placeholder} ~s~already exists.";
                    break;
                case CommonErrors.CouldNotLoadSave:
                    outputMessage = $"Loading of~r~{placeholder} ~s~failed! Is the saves file corrupt?";
                    break;
                case CommonErrors.CouldNotLoad:
                    outputMessage = $"Could not load~r~{placeholder}~s~, sorry!";
                    break;
                case CommonErrors.PedNotFound:
                    outputMessage = $"The specified ped could not be found.{placeholder}";
                    break;
                case CommonErrors.PlayerNotFound:
                    outputMessage = $"The specified player could not be found.{placeholder}";
                    break;
                case CommonErrors.WalkingStyleNotForMale:
                    outputMessage = $"This walking style is not available for male peds.{placeholder}";
                    break;
                case CommonErrors.WalkingStyleNotForFemale:
                    outputMessage = $"This walking style is not available for female peds.{placeholder}";
                    break;
                case CommonErrors.RightAlignedNotSupported:
                    outputMessage = $"Right aligned menus are not supported for ultra wide aspect ratios.{placeholder}";
                    break;

                case CommonErrors.UnknownError:
                default:
                    outputMessage = $"An unknown error occurred, sorry!{placeholder}";
                    break;
            }
            return outputMessage;
        }
    }
    #endregion

    #region Notifications Class
    /// <summary>
    /// Notifications class to easilly show notifications using custom made templates,
    /// or completely custom style if none of the templates are fitting for the current task.
    /// </summary>
    public static class Notify
    {
        /// <summary>
        /// Show a custom notification above the minimap.
        /// </summary>
        /// <param name="message">Message to display.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        public static void Custom(string message, bool blink = true)
        {
            Notification.Show(message, blink);
        }

        /// <summary>
        /// Show a notification with "Alert: " prefixed to the message.
        /// </summary>
        /// <param name="message">The message to be displayed on the notification.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        public static void Alert(string message, bool blink = true)
        {
            Custom("~y~~h~Alert~h~~s~: " + message, blink);
        }

        /// <summary>
        /// Show a notification with "Alert: " prefixed to the message.
        /// </summary>
        /// <param name="errorMessage">The error message template.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        /// <param name="placeholderValue">An optional string that will be replaced inside the error message template.</param>
        public static void Alert(CommonErrors errorMessage, bool blink = true, string placeholderValue = null)
        {
            string message = ErrorMessage.Get(errorMessage, placeholderValue);
            Alert(message, blink);
        }

        /// <summary>
        /// Show a notification with "Error: " prefixed to the message.
        /// </summary>
        /// <param name="message">The message to be displayed on the notification.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        public static void Error(string message, bool blink = true)
        {
            Custom("~r~~h~Error~h~~s~: " + message, blink);
            Debug.Write("[vMenu] [ERROR] " + message + "\n");
        }

        /// <summary>
        /// Show a notification with "Error: " prefixed to the message.
        /// </summary>
        /// <param name="errorMessage">The error message template.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        /// <param name="placeholderValue">An optional string that will be replaced inside the error message template.</param>
        public static void Error(CommonErrors errorMessage, bool blink = true, string placeholderValue = null)
        {
            string message = ErrorMessage.Get(errorMessage, placeholderValue);
            Error(message, blink);
        }

        /// <summary>
        /// Show a notification with "Info: " prefixed to the message.
        /// </summary>
        /// <param name="message">The message to be displayed on the notification.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        public static void Info(string message, bool blink = true)
        {
            Custom("~b~~h~Info~h~~s~: " + message, blink);
        }

        /// <summary>
        /// Show a notification with "Success: " prefixed to the message.
        /// </summary>
        /// <param name="message">The message to be displayed on the notification.</param>
        /// <param name="blink">Should the notification blink 3 times?</param>
        public static void Success(string message, bool blink = true)
        {
            Custom("~g~~h~Success~h~~s~: " + message, blink);
        }
    }
    #endregion

    #region Custom Subtitle Class
    /// <summary>
    /// Custom Subtitle class used to display subtitles using preformatted templates.
    /// Optionally you can also use a blank/custom style if you don't want to use an existing template.
    /// </summary>
    public static class Subtitle
    {
        /// <summary>
        /// Custom (white/custom text style subtitle)
        /// </summary>
        /// <param name="message">The message to be displayed.</param>
        /// <param name="duration">(Optional) duration in ms.</param>
        public static void Custom(string message, int duration = 2500)
        {
            Screen.ShowSubtitle(message, duration);
        }

        /// <summary>
        /// Alert (yellow text subtitle).
        /// </summary>
        /// <param name="message">The message to be displayed.</param>
        /// <param name="duration">(Optional) duration in ms.</param>
        /// <param name="prefix">(Optional) add a prefix to your message, if you use this, only the prefix will be colored. The rest of the message will be left white.</param>
        public static void Alert(string message, int duration = 2500, string prefix = null)
        {
            Custom((prefix != null ? "~y~" + prefix + " ~s~" : "~y~") + message, duration);
        }

        /// <summary>
        /// Error (red text subtitle).
        /// </summary>
        /// <param name="message">The message to be displayed.</param>
        /// <param name="duration">(Optional) duration in ms.</param>
        /// <param name="prefix">(Optional) add a prefix to your message, if you use this, only the prefix will be colored. The rest of the message will be left white.</param>
        public static void Error(string message, int duration = 2500, string prefix = null)
        {
            Custom((prefix != null ? "~r~" + prefix + " ~s~" : "~r~") + message, duration);
        }

        /// <summary>
        /// Info (blue text subtitle).
        /// </summary>
        /// <param name="message">The message to be displayed.</param>
        /// <param name="duration">(Optional) duration in ms.</param>
        /// <param name="prefix">(Optional) add a prefix to your message, if you use this, only the prefix will be colored. The rest of the message will be left white.</param>
        public static void Info(string message, int duration = 2500, string prefix = null)
        {
            Custom((prefix != null ? "~b~" + prefix + " ~s~" : "~b~") + message, duration);
        }

        /// <summary>
        /// Success (green text subtitle).
        /// </summary>
        /// <param name="message">The message to be displayed.</param>
        /// <param name="duration">(Optional) duration in ms.</param>
        /// <param name="prefix">(Optional) add a prefix to your message, if you use this, only the prefix will be colored. The rest of the message will be left white.</param>
        public static void Success(string message, int duration = 2500, string prefix = null)
        {
            Custom((prefix != null ? "~g~" + prefix + " ~s~" : "~g~") + message, duration);
        }
    }
    #endregion

    public static class HelpMessage
    {
        public enum Label
        {
            EXIT_INTERIOR_HELP_MESSAGE
        }

        private static Dictionary<Label, KeyValuePair<string, string>> labels = new Dictionary<Label, KeyValuePair<string, string>>()
        {
            [Label.EXIT_INTERIOR_HELP_MESSAGE] = new KeyValuePair<string, string>("EXIT_INTERIOR_HELP_MESSAGE", "Press ~INPUT_CONTEXT~ to exit the building.")
        };

        public static void Custom(string message) => Custom(message, 6000, true);
        public static void Custom(string message, int duration) => Custom(message, duration, true);
        public static void Custom(string message, int duration, bool sound)
        {
            if (Function.Call<bool>(Hash.IS_HELP_MESSAGE_BEING_DISPLAYED))
            {
                Function.Call(Hash.CLEAR_ALL_HELP_MESSAGES);
            }
            Screen.ShowHelpTextThisFrame(message);
        }

        public static void CustomLooped(Label label)
        {
            Screen.ShowHelpTextThisFrame(labels[label].Key);
        }
    }
}