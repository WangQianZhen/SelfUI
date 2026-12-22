# S2｜AR Scan 場景實作與驗收

## 現況與範圍

- 專案：SelfUI（Unity 6000.3.17f1 / Input System）。
- S2 基礎場景在分支原本只有 Main Camera、Directional Light、Global Volume。
- 已提供 Unity Editor 建置工具 `Assets/Editor/S2ScanSceneBuilder.cs`：在 **開啟 S2.unity 時**自動建立 `S2_Scan_UI`；也可手動點選 **Tools → S2 → Build Scan UI**。
- 掃描 UI：深橄欖綠頂欄、Home 按鈕、中央 SCAN、右方書本/選單入口、透明的四角掃描框、英文引導、底部狀態欄。
- `S2ScanUI.cs`：首次辨識寫入 PlayerPrefs、再掃顯示 ALREADY COLLECTED、記錄選擇植物、短暫提示後切到 S3。
- `S2PlantTargetObserver.cs`：訂閱 Vuforia Image Target 的 TRACKED 事件。套件未安裝時仍可編譯；Vuforia 安裝後自動使用 VUFORIA_ENABLED 條件編譯。
- 尚未完成：**真實 AR 相機及 Target 綁定**。使用者已提供正式 Vuforia Dataset `20260929AR-first (1)(2).unitypackage`，裡面已更新為 5 張 Image Target，包含台灣水龍（第五張）。仍需在本機匯入資料庫、加入 ARCamera、設定 App License Key（不要提交到公開 GitHub）並用手機測試。
- 附件 `add-vuforia-package-11-4-4.unitypackage` 是 **11.4.4 安裝器**，內含 `com.ptc.vuforia.engine-11.4.4.tgz`，不是植物 Target Database。範本 ZIP 主要是專案架構、Input System 開發規範，並非可直接替代 SelfUI 的完整遊戲。

## 在 Unity 中產生 S2

1. 從 GitHub 切換並 Pull `feature/s2-scan`。
2. 用 Unity 6000.3.17f1 開啟 SelfUI 專案，確保 Console 沒有編譯錯誤。
3. 開啟 `Assets/Scenes/S2.unity`，應自動出現 `S2_Scan_UI`。如果沒有，選單 Tools → S2 → Build Scan UI。
4. 按 Ctrl+S；確認 Game 視窗顯示英文 Scan、四角辨識框、底部狀態文字。UI 不含假相機畫面，也不會覆蓋真實 AR 畫面。
5. 若是由 Editor 在本機建出的 S2.unity 變更，請把 `Assets/Scenes/S2.unity` 及新增的 .meta 提交到目前分支。

## 安裝 Vuforia 11.4.4

1. Unity → Assets → Import Package → Custom Package，選擇上傳的 `add-vuforia-package-11-4-4.unitypackage`，Import。
2. 安裝器會詢問是否安裝/更新 Vuforia 11.4.4，按 Update。等待 Package Manager 完成。
3. 確認 Package Manager 有 `com.ptc.vuforia.engine`；不要自行升級 Unity。
4. 返回 S2，先停用（或刪除）舊的 **Main Camera**，從 **GameObject → Vuforia Engine → AR Camera** 新增 ARCamera。
5. 在 Vuforia Configuration 貼入專案的 App License Key。**金鑰不要提交到公開倉庫、截圖或傳到聊天裡。**
6. 在 **Assets → Import Package → Custom Package** 匯入使用者提供的 **`20260929AR-first (1)(2).unitypackage`**（這是正式 Vuforia Dataset），其中包含 `Assets/StreamingAssets/Vuforia/20260929AR-first.dat`、`20260929AR-first.xml` 與五張預覽圖，不是 Vuforia Engine 安裝器。
7. **GameObject → Vuforia Engine → Image Target** 建立五個 ImageTarget，選 From Database，資料庫設為 **`20260929AR-first`**，目標分別選 `plant_01` 到 `plant_05`。
8. 在每個 ImageTarget 上新增 `S2PlantTargetObserver`，於 Inspector 的 `Plant Id` **嚴格依照下表**設定。若 `Scan UI` 未指派，執行時會在場景內尋找 `S2ScanUI`。
9. 在 Android 裝置上測試攝影機授權、Target TRACKED 事件、切換 S3、收藏記錄。沒有 Vuforia Database 或 License 時不會真正辨識。

## 20260929AR-first 正式 Dataset：五張植物圖卡（最新版 20260929AR-first (1)(2).unitypackage）

| Vuforia Target Name | 圖卡名稱（圖片上文字） | S2PlantId |
|---|---|---|
| `plant_01` | 美人樹 | `MeiRenShu` |
| `plant_02` | 合子草 | `HeZiCao` |
| `plant_03` | 土丁桂 | `TuDingGui` |
| `plant_04` | 水丁香 | `ShuiDingXiang` |
| `plant_05` | 臺灣水龍 | `TaiWanShuiLong` |

檢查來源：使用者提供的 `20260929AR-first (1)(2).unitypackage`，`Assets/StreamingAssets/Vuforia/20260929AR-first.xml` 列出 5 個 ImageTarget，並以套件內 `Assets/Editor/Vuforia/ImageTargetTextures/20260929AR-first/plant_0X_scaled.jpg` 圖片核對植物名稱。不得將此資料庫描述為五張皆已完成。


## 儲存規則與 S3 銜接

- 首次辨識存 `PlayerPrefs.SetInt("FZS_Unlocked_" + PlantId, 1)`。
- 再次辨識顯示 `ALREADY COLLECTED`；首次顯示 `NEW PLANT DISCOVERED`。
- 進入 S3 前儲存 `FZS_SelectedPlant` 字串，目前已整合 LUH 版本的 S3：S2 透過 `PlantInfoController.OpenPlant(plantId)` 傳送 1～5 的植物 ID，`FZS_SelectedPlant` 額外保留作為相容紀錄。
- 已合併 LUH/S3 的植物介紹內容、PJH/S4 的收藏 UI 與五種植物文字；但尚未經 Unity Editor／Android 執行驗收，不應宣稱已測試通過。

## 驗收清單

- [ ] 開啟 S2 自動出現 UI，文字無缺字，Home 可回 S1，右上可到 S4。
- [ ] Unity Console 無新增編譯錯誤。
- [ ] Vuforia 11.4.4 已安裝，ARCamera 啟用，已設定 License（不外傳）。
- [ ] 五張現有目標（plant_01~05）已建立，且每張對應正確植物。
- [ ] 已從最新版 Dataset 建立 `plant_05` 臺灣水龍的 Image Target 並測試。
- [ ] 掃描五張圖卡都能觸發對應 OnRecognized。
- [ ] 首次顯示 NEW PLANT DISCOVERED，重掃顯示 ALREADY COLLECTED。
- [ ] 辨識 plant_01～plant_05 後，LUH/S3 透過 PlantInfoController 接收正確的 1～5 植物 ID。
- [ ] Android 真機確認攝影機權限、旋轉、畫面安全區、掃描框與按鈕點擊。

## 目前驗證

程式與 Editor 建置工具已提交 GitHub；已檢查最新提供的五目標 Vuforia Dataset，但 Dataset 本身尚未匯入 GitHub／Unity 場景，亦未在 Unity Editor／Android 真機測試；第五張台灣水龍已確認包含在新版 Dataset，亦無授權資訊。故**不能聲稱真實 AR 掃描成功**。
