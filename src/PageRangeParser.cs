namespace PdfToJpgTool;

internal static class PageRangeParser
{
    public static IReadOnlyList<int> Parse(string pageRange, int pageCount)
    {
        if (pageCount < 1)
        {
            return Array.Empty<int>();
        }

        if (string.IsNullOrWhiteSpace(pageRange))
        {
            return Enumerable.Range(0, pageCount).ToArray();
        }

        var pages = new SortedSet<int>();
        var parts = pageRange.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var part in parts)
        {
            if (part.Contains('-'))
            {
                var bounds = part.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (bounds.Length != 2 ||
                    !int.TryParse(bounds[0], out var start) ||
                    !int.TryParse(bounds[1], out var end))
                {
                    throw new ArgumentException($"页面范围格式不正确：{part}");
                }

                if (start > end)
                {
                    throw new ArgumentException($"页面范围起始页不能大于结束页：{part}");
                }

                AddRange(pages, start, end, pageCount);
            }
            else
            {
                if (!int.TryParse(part, out var page))
                {
                    throw new ArgumentException($"页面范围格式不正确：{part}");
                }

                AddRange(pages, page, page, pageCount);
            }
        }

        if (pages.Count == 0)
        {
            throw new ArgumentException("页面范围没有包含任何有效页。");
        }

        return pages.ToArray();
    }

    private static void AddRange(SortedSet<int> pages, int start, int end, int pageCount)
    {
        if (start < 1 || end > pageCount)
        {
            throw new ArgumentException($"页面范围超出 PDF 页数。当前 PDF 共 {pageCount} 页。");
        }

        for (var page = start; page <= end; page++)
        {
            pages.Add(page - 1);
        }
    }
}
