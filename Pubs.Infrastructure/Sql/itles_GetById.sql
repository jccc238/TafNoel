SELECT
    title_id,
    title,
    type,
    pub_id,
    price,
    advance,
    royalty,
    ytd_sales,
    notes,
    pubdate
FROM dbo.titles
WHERE title_id = @Id;
