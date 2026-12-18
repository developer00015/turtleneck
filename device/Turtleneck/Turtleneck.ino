#include <FirebaseArduino.h>
#include <ESP8266WiFi.h>
#include "Wire.h"
#include <MPU6050_light.h>
#include <SSD1306.h>
#include <LiquidCrystal_I2C.h>
#include <SPI.h>
#include <Adafruit_GFX.h> // adafruit의 그래픽 관련 라이브러리
#include <Adafruit_SSD1306.h>
#include <NTPClient.h>//시간을 받기 위한 NTP 라이브러리 헤더파일 추가
#include <WiFiUdp.h>//UDP통신을 사용하기 위한 헤더파일 추가
#include <time.h>
#include "secrets.h" // Wi-Fi, Firebase 접속 정보
#define VIBRATE D7
#define SCREEN_WIDTH 128 // OLED display width, in pixels
#define SCREEN_HEIGHT 32 // OLED display height, in pixels
#define SCREEN_ADDRESS 0x3C ///< See datasheet for Address; 0x3D for 128x64, 0x3C for 128x32
#define OLED_RESET -1
Adafruit_SSD1306 display(SCREEN_WIDTH, SCREEN_HEIGHT, &Wire, OLED_RESET);
WiFiUDP ntpUDP;
NTPClient timeClient(ntpUDP);
SSD1306 lcd(0x27, 16, 2);
MPU6050 mpu(Wire);
int number = 0;
int count = 0;
String countPath;
unsigned long lastLoadTry = 0;

void setup() {
  Serial.begin(115200);
  WiFi.begin(ssid, password);
  Serial.println();
  Serial.print("Connecting to Wi-Fi");
  while (WiFi.status() != WL_CONNECTED)
  {
    Serial.print(".");
    delay(300);
  }

  Wire.begin();
  byte status = mpu.begin();
  Serial.print(F("MPU6050 status : "));
  Serial.println(status);
  while (status != 0){}
  Serial.println(F("Calculating offsets, do not move MPU6050"));
  delay(1000);
  mpu.calcOffsets();
  Serial.println("Done!\n");
  pinMode(VIBRATE, OUTPUT);
  Firebase.begin(FIREBASE_HOST, FIREBASE_AUTH);
  display.begin(SSD1306_SWITCHCAPVCC, 0x3c);
  delay(500);
 //display.begin(SSD1306_SWITCHCAPVCC, 0x3c);   // 초기화 완료

  display.display();
  delay(500);

  display.setTextSize(2);
  display.setTextColor(WHITE);
  display.clearDisplay();
  display.setCursor(0, 14);//출력 문자 위치
  display.print("Count : ");
  display.display();

  display.print(number);
  timeClient.begin();//NTP클라이언트 초기화
  timeClient.setTimeOffset(32400); //한국은 GMT+9이므로 9*3600=32400
  //처음 시간 받아올 때까지 대기
  while (!timeClient.forceUpdate()) {
    delay(500);
  }

}

void loop() {
  timeClient.update(); //NTP 시간 갱신 (1분 간격)
  //오늘 날짜로 경로 생성 (/Count1/년/월/일)
  time_t now = timeClient.getEpochTime();
  struct tm *t = gmtime(&now);
  String todayPath = "/Count1/" + String(t->tm_year + 1900) + "/" + String(t->tm_mon + 1) + "/" + String(t->tm_mday);

  //날짜 바뀌거나 재부팅 시 DB 값부터 이어서 카운트
  //읽기 실패 시 5초 후 다시 시도
  if (todayPath != countPath && (lastLoadTry == 0 || millis() - lastLoadTry >= 5000)) {
    lastLoadTry = millis();
    int saved = Firebase.getInt(todayPath);
    if (Firebase.failed()) {
      Serial.println(Firebase.error());
    } else {
      countPath = todayPath;
      number = saved;

      //읽어온 횟수 OLED에 표시
      display.clearDisplay();
      display.setCursor(0, 14);
      display.print("Count : ");
      display.print(number);
      display.display();
    }
  }

  mpu.update();
  delay(100);
  int Xangle = mpu.getAngleX();
  count++;

  Serial.print("X Angle: ");//변경 코드 0918 2123
  Serial.println(Xangle);//변경 코드 0918 2123

  while (Xangle > 10 && count%50 == 0){
    number = number + 1;

    display.display();
    delay(500);

    display.setTextSize(2);
    display.setTextColor(WHITE);
    display.clearDisplay();
    display.setCursor(0, 14); //출력 문자 위치
    display.print("Count : ");
    display.display();

    display.print(number);
    display.display();
    digitalWrite(VIBRATE, HIGH);
    delay(2500);
    digitalWrite(VIBRATE, LOW);
    count = 1; //0918 1012
    count++;

    //DB 값 읽은 뒤에만 저장 (기존 기록 덮어쓰기 방지)
    if (countPath == todayPath) {
      Firebase.setInt(countPath, number);
      if (Firebase.failed()) {
        Serial.println(Firebase.error());
      }
    }
  }

}
