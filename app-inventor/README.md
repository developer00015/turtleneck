# 앱 (MIT App Inventor)

`Turtleneck.aia`는 App Inventor 프로젝트 파일입니다. 블록 코딩 도구라 GitHub에서는 내용을 바로 볼 수 없어서, 화면과 블록을 글로 정리했습니다.

**여는 법:** https://ai2.appinventor.mit.edu → Projects → Import project (.aia) from my computer
가져온 뒤 `Daily` 화면의 `FirebaseDB1` 컴포넌트에 `FirebaseURL`과 `FirebaseToken`을 본인 값으로 넣어야 합니다.

## Screen1 (첫 화면)
- "거북목 교정기" 제목, 이미지, 버튼 2개
- `데이터 분석` → Daily 화면, `착용 / 사용방법` → Wear 화면

## Daily (데이터 분석, 가로 화면)
- 막대 차트(Chart1) + Firebase Realtime Database 연결(FirebaseDB1, ProjectBucket `Count1`)

```
when Daily.Initialize
  for each day from 1 to 31
    FirebaseDB1.GetValue  tag = "/2024/9/" + day   (없으면 "0")

when FirebaseDB1.GotValue (tag, value)
  for each nu from 1 to 31
    if value ≠ 0
      if tag = "/2024/9/1"            → ChartData2D1.AddEntry(x = 0, y = value)
      else if tag = "/2024/9/" + nu   → ChartData2D1.AddEntry(x = nu - 1, y = value)
    global Under에 "nu일" 추가 → Chart1.Labels = global Under
```
2024년 9월 1~31일의 하루 진동 횟수(`Count1/2024/9/일`)를 읽어 막대 차트로 그립니다.

## Wear (착용 / 사용 방법)
- 착용 방법 2단계, 사용 방법 4단계를 글로 안내
- `뒤로가기` → Screen1
