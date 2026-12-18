IF NOT EXISTS (SELECT 1
               FROM   dbo.ReceiptOptions WITH (UPDLOCK, HOLDLOCK)
               WHERE  OptionType = @type
                      AND OptionValue = @value)
    INSERT  INTO dbo.ReceiptOptions (OptionType, OptionValue, SortOrder)
    VALUES                         (@type, @value, @sort);