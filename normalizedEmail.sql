SELECT Id, Email, NormalizedEmail, UserName, NormalizedUserName FROM AspNetUsers;

UPDATE AspNetUsers
SET 
    NormalizedEmail = UPPER(Email),
    NormalizedUserName = UPPER(UserName)
WHERE NormalizedEmail IS NULL OR NormalizedUserName IS NULL;

delete FROM AspNetUsers