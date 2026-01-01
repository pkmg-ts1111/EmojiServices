Claude.ai, 2026/01/01
=========================
佈署平台：
 - Windows App
使用程式語言／工具：
 - Visual Studio 2022, C# WPF, .NET 8
 - 使用 Models/ Services/ 架構
軟體功能：
 - 顯示彩色的 Emoji 字符
 - 將選取的 Emoji 字符轉成 "彩色的PNG file" and/or "彩色的icon file"
AppName:
 - EmojiServices
----
Application:
  軟體開啟時 --
    1. 若工作目錄下存在 [AppName].json 且 .AppName 的值為 [AppName]，則讀取此檔案
        - 把 .EmojiVersion 的值設定為要讀取的版本
        - 把 .PngSize 的值設定為 PNG file 的 size
        - 以 .SaveIcon 的值設定是否同時存 icon file
      1.1 若沒有合於規定的 [AppName].json 則預設 EmojiVersion 為 12.1，PngSize 為 128，SaveIcon = false
      1.2 依照 EmojiVersion / PngSize / SaveIcon 的值在對應的 MenuItem 對應項目中打勾
    2. 讀取 https://www.unicode.org/Public/emoji/[EmojiVersion]/emoji-test.txt，以此設定 MainWindow 內容
      2.1 emoji-test.txt 設定完畢後，再讀取 [AppName].json(if valide) .Favorites 記錄的 Emoji 顯示於最後一個 Tab/ListView
        - 若沒有 .Favorites 則 Tab Favorites 顯示為空白
  軟體結束時 --
    將 EmojiVersion / PngSize / SaveIcon / Favorites 存到 [AppName].json
----
MainWindow:
  TitleBar: [AppName] - [Selected Emoji]
  ----
  <DockPanel >
  <MenuItem DockPanel.Dock="Top">
    <MenuItem Header="File">
      <MenuItem Header="Open..." />
        功能：開啟 emoji file
      <MenuItem Header="Save icon file" />
        功能：是否在存 PNG 時一併存 icon
      <MenuItem Header=Exit" />
        功能：結束 app
    </MenuItem>
    <MenuItem Header="Version">
      MenuItem -- "10.0" / "11.0" / "12.0" / "12.1"(checked) / "13.0" / "14.0" / "15.0" / "15.1" / "16.0" / "17.0"
    </MenuItem>
    <MenuItem Header="Size">
      MenuItem -- "96x96" / "128x128(checked)" / "192x192" / "256/256"
    </MenuItem>
  </MenuItem>
  <Grid row *2 (auto, *)>
    <row 0: TabControl />
      作用：每個 group 產生一個 Tab
    <row 1: DockPanel>
      <TreeView DockPanel.Dock="Left" />
        作用：顯示選取的 Tab/group 的所有 subgroup。預設為 Tab Favorites
      <ListView column *3>
        作用：顯示選取的 subgroup 下所有 component & fully-qualified 的項目
        <col 0: Emoji字符 />
        <col 1: 官方名稱 />
        <col 2: Unicode code point />
        功能：
          1. 在 Emoji 上 double click 時，以官方名稱為預設檔名，將 Emoji 轉存成 png and/or icon
          2. 在 Emoji 上按下滑鼠右鍵時，Popup Menu: "Copy to Clipboard" | "Add to Favorites"
            - Add to Favorites 需同步在 Tab Favorites 的 ListView 上顯示所選的 Emoji
    </row 1>
  </Grid>
  <StatusBar DockPanel.Dock="Bottom" />
    作用：顯示讀取的 group / subgroup / Emoji 數量
  </DockPanel>

=========================
bug --
issue 1. 顯示的 Emoji 是單色的
issue 2. 儲存的 png / icon 都是單色的

============================================
shortcoming --

============================================
features --
issue 1. 變更 TitleBar 與可執行檔的 icon
issue 2. 增加 About
