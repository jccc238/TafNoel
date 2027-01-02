SELECT
    title_id,
    title,
    type,
    price,
    pubdate
FROM dbo.titles
WHERE title_id = @Id;