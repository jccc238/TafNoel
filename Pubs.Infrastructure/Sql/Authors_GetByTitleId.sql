SELECT
    a.au_id,
    a.au_fname,
    a.au_lname,
    a.phone,
    a.city,
    a.state
FROM dbo.authors a
INNER JOIN dbo.titleauthor ta ON a.au_id = ta.au_id
WHERE ta.title_id = @TitleId
ORDER BY ta.au_ord;
