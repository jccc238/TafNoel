SELECT
    stor_id,
    ord_num,
    ord_date,
    qty,
    payterms
FROM dbo.sales
WHERE title_id = @TitleId;
