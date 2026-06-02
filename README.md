# pdf2jpg

`pdf2jpg` is a small Windows desktop tool that converts every page of a PDF document into JPG images. It is designed for office and archive workflows: unzip, double-click, choose PDFs, set a few practical parameters, and export images.

## Features

- Convert one or multiple PDF files to JPG.
- Choose DPI for output clarity and image size.
- Choose JPG quality for file size control.
- Convert all pages or selected page ranges.
- Choose three-digit or four-digit output numbering.
- Keep batch outputs organized by source PDF name.
- Run as a self-contained Windows app without installing .NET, Python, Adobe, Ghostscript, or Poppler.

## Download

Download the Windows package from the GitHub Release:

- `pdf2jpg-win-x64.zip`

Unzip it and double-click:

```text
PDF转JPG工具.exe
```

## Inputs

| Input | Required | Description |
| --- | --- | --- |
| PDF files | Yes | One or more `.pdf` files |
| Output folder | No | Defaults to `_jpg_output` next to the source PDF |
| DPI | No | Default `200`; controls image resolution |
| JPG quality | No | Default `90`; range `1-100` |
| Page range | No | Empty means all pages; supports `1-5,8,10-12` |
| Number digits | No | Default `4`; choose `3` for `001` or `4` for `0001` |
| Overwrite existing files | No | Disabled by default to avoid accidental replacement |

## Outputs

For a single PDF:

```text
output/
  filename-0001.jpg
  filename-0002.jpg
```

For multiple PDFs:

```text
output/
  file-a/
    file-a-0001.jpg
  file-b/
    file-b-0001.jpg
```

Output numbers start from `001` for three-digit mode or `0001` for four-digit mode. If a page range is selected, numbering still starts from the first generated JPG in that conversion.

## Recommended Settings

| Setting | Recommended | Notes |
| --- | --- | --- |
| DPI | `200` | Good balance for most office documents |
| JPG quality | `90` | Good quality without excessive file size |
| Page range | empty | Converts all pages |
| Number digits | `4` | Produces names like `filename-0001.jpg` |
| Overwrite | off | Safer for archive and production work |

DPI guidance:

- `150`: fast preview, smaller files.
- `200`: default office use.
- `300`: archive, print, or OCR preprocessing.
- `600`: high precision, slower and larger output.

## Build From Source

Requirements for development:

- Windows
- .NET 8 SDK

Build a self-contained Windows release:

```powershell
.\build.ps1
```

The output is written to:

```text
dist/
```

The project intentionally uses a directory-based self-contained release instead of a compressed single exe. PDFium depends on a native `pdfium.dll`, and the directory release is more reliable across Windows machines.

## Verification

The current release was smoke-tested with a real PDF:

- Command exited with code `0`.
- One selected page was converted successfully.
- Generated JPG was readable.
- Example output size: `992 x 1403` at `120 DPI`.

## License

MIT License. See [LICENSE](LICENSE).
