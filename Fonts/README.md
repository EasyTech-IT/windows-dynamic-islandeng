# Fonts

The island is rendered using the **SF Pro** font. During build, all `*.otf` and `*.ttf` files from this folder are embedded into the exe, so the appearance does not depend on fonts installed in the system.

The island icons are also from SF Pro: the font contains SF Symbols (codes `U+100000` and above), and `Icon.cs` extracts their contours from the `SF Pro Text` Medium weight. Symbol names are not recorded in the font, so in `Icon.cs`, the symbol name from the SF Symbols app is listed next to the code.

SF Pro belongs to Apple and is distributed under its license terms ([developer.apple.com/fonts](https://developer.apple.com/fonts/)); the license of this repository does not apply to the font files.

If you remove the files from here, text will be rendered using `Segoe UI Variable` (or `Segoe UI`), and icons will not be available.
