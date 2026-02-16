// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
const uint8_t BTN_PIN = 2;      // Button pin
const uint8_t LED_PIN = 13;     // LED pin

uint8_t buttonPrevState = LOW; // Stores last button state
uint8_t ledState = LOW;        // Stores LED state

void setup()
{
  pinMode(BTN_PIN, INPUT_PULLUP); // Button input
  pinMode(LED_PIN, OUTPUT);       // LED output
  Serial.begin(9600);             // Start serial monitor
}

void loop()
{
  uint8_t buttonState = digitalRead(BTN_PIN); // Read button

  Serial.print(buttonState);
  Serial.print(buttonPrevState);
  Serial.print(ledState);
  Serial.println();

  if (buttonState != buttonPrevState) // If button state changed
  {
    ledState = !ledState;             // Change LED state
    digitalWrite(LED_PIN, ledState);
  }
  buttonPrevState = buttonState;      // Save button state
  delay(500);                         // Small delay
}

//const uint8_t BTN_PIN = 2;      // Button pin
const uint8_t LED_PIN = 13;     // LED pin
volatile bool ledState = LOW;   // Stores LED state
void toggleLED()
{
  ledState = !ledState;         // Toggle LED
  digitalWrite(LED_PIN, ledState);
}
void setup()
{  pinMode(BTN_PIN, INPUT_PULLUP);   // Button input
  pinMode(LED_PIN, OUTPUT);         // LED output
  attachInterrupt(digitalPinToInterrupt(BTN_PIN), toggleLED, FALLING);
}
void loop()
{
  // Handled by interrupt and no polling required
}
