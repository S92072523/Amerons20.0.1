# Copy and rename About Us images from backup to public/Image

# Hero image (row 1, col 1)
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Hero_Desktop_1440x650_2x_9b52d254-619b-47eb-b5e0-66c4e1e4dd8c.jpg" -Destination ".\frontend\public\Image\aboutpage_row1_col1.jpg" -Force

# Quote band image 1 (row 2, col 1)
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Quote_Desktop_1440x650_2x_c8f08899-caf7-43a3-be5c-1ef3d679e058.jpg" -Destination ".\frontend\public\Image\aboutpage_row2_col1.jpg" -Force

# Quote band image 2 (row 2, col 2)
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Quote_Desktop_1440x650_2.jpg" -Destination ".\frontend\public\Image\aboutpage_row2_col2.jpg" -Force

# Large sections row 3
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Sustainability_Desktop_815x670_2x_87add213-0b39-43ce-835c-bef03af33680.jpg" -Destination ".\frontend\public\Image\aboutpage_row3_col1.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Artisans_Desktop_815x670_2x_561f2d26-310b-4c20-aea1-e19017635bee.jpg" -Destination ".\frontend\public\Image\aboutpage_row3_col2.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Inclusive_Desktop_815x670_61894dfd-b7e5-4355-9cad-ffe7c776a1bd.jpg" -Destination ".\frontend\public\Image\aboutpage_row3_col3.jpg" -Force

# Large sections row 4
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Philanthropy_Desktop_815x670_2x_fa37630a-d285-4ce0-b3bc-d9d552c0ec27.jpg" -Destination ".\frontend\public\Image\aboutpage_row4_col1.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Seaqual_Desktop_640x480_2x_4b05c473-857d-45a3-91ba-80dc9af7e2b8.jpg" -Destination ".\frontend\public\Image\aboutpage_row4_col2.jpg" -Force

# Additional sections and cards
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_NorthCarolina_Desktop_1440x650_2x_8c01cb57-f551-4721-88a7-ad4e252d2cf8.jpg" -Destination ".\frontend\public\Image\aboutpage_row5_col1.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_SmallWorld_Desktop_640x480_25fbaeeb-0dc4-427d-9712-19117a77759d.jpg" -Destination ".\frontend\public\Image\aboutpage_row5_col2.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_GlobalDental_Desktop_640x480_2x_3950f7f9-44a7-487d-8b0f-d1294e9e000e.jpg" -Destination ".\frontend\public\Image\aboutpage_row5_col3.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_ReycledMetal_Desktop_640x480_2x_937f9ffa-c63b-41cf-82ca-3a103f106c13.jpg" -Destination ".\frontend\public\Image\aboutpage_row6_col1.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_AmericanForests_Desktop_640x480_2x_eadeac07-efec-430d-bd7a-da814f894f39.jpg" -Destination ".\frontend\public\Image\aboutpage_row6_col2.jpg" -Force
Copy-Item -LiteralPath "D:\Programs Setup\AMERONS\AEcom\Git\Amerons\backup\About Us _ Arhaus_files\AboutUs_Habitat_Desktop_640x480_2x_2ad46294-cc06-4e20-ae2e-c58edd1241c4.jpg" -Destination ".\frontend\public\Image\aboutpage_row6_col3.jpg" -Force

Write-Host "Images copied successfully!" -ForegroundColor Green
