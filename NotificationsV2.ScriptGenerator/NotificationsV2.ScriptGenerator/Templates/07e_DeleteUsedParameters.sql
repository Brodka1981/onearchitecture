PRINT ('/* == #UsedParameters# ST: '{0}' - NT: '{1}' - Language: {2} - Channel: {3} ========================================================== */');
DELETE FROM [UsedParameters] WHERE [NotificationID] = @NotificationID AND [LanguageID] = {2} AND [ChannelID] = {3};
