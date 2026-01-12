PRINT ('/* == #UsedResources# ST: '{0}' - NT: '{1}' - Language: {2} - Channel: {3} ========================================================== */');
DELETE FROM [UsedResources] WHERE [NotificationID] = @NotificationID AND [LanguageID] = {2} AND [ChannelID] = {3};
