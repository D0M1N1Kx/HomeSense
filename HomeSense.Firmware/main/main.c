#include <stdio.h>
#include "dht11.h"
#include "esp_err.h"
#include "freertos/FreeRTOS.h"
#include "freertos/projdefs.h"
#include "wifi_client.h"
#include "esp_log.h"

static const char *TAG = "MAIN";

#define WIFI_SSID ""
#define WIFI_PASS ""
#define API_DEVICES_NEW "http://192.168.11.208:5000/devices/new"
#define API_DEVICES_INIT "http://192.168.11.208:5000/devices/init"
#define API_TELEMETRY "http://192.168.11.208:5000/telemetry"

#define DHT11_PIN GPIO_NUM_4
#define CONNECTION_TIMEOUT 5

static const char *ROOM_NAME = "Szoba1";
static const int READING_INTERVAL_SEC = 10;

void app_main(void)
{
    if (wifi_connect_sta(WIFI_SSID, WIFI_PASS, 15000) != ESP_OK) {
        ESP_LOGE(TAG, "Can't connect to the WiFi!");
        return;
    }

    dht11_t dht11_sensor;
    dht11_sensor.dht11_pin = DHT11_PIN;

    char mac_address[18] = {0};

    vTaskDelay(pdMS_TO_TICKS(1000));

    if (wifi_is_connected()) {
        if (get_sta_mac_string(mac_address, sizeof(mac_address)) == ESP_OK) {
            char payload[160];
            snprintf(payload, sizeof(payload), "{\"macAddress\":\"%s\",\"roomName\":\"%s\",\"readingIntervalSec\":%d}", mac_address, ROOM_NAME, READING_INTERVAL_SEC);

            int status = 0;
            esp_err_t err = http_post_json(API_DEVICES_NEW, payload, &status);
            if (err == ESP_OK) {
                ESP_LOGI(TAG, "HTTP POST done, status: %d", status);
            } else {
                ESP_LOGW(TAG, "HTTP POST error: %s", esp_err_to_name(err));
            }

            snprintf(payload, sizeof(payload), "{\"macAddress\":\"%s\"}", mac_address);
            esp_err_t err1 = http_post_json(API_DEVICES_INIT, payload, &status);
            if (err1 == ESP_OK) {
                ESP_LOGI(TAG, "HTTP POST done, status: %d", status);
            } else {
                ESP_LOGW(TAG, "HTTP POST error: %s", esp_err_to_name(err));
            }
        }
    }

    while (1) {
        if (wifi_is_connected() && !dht11_read(&dht11_sensor, CONNECTION_TIMEOUT)) {
            printf("Temp: %.1f, Humidity: %.1f\n", dht11_sensor.temperature, dht11_sensor.humidity);

            char payload[160];
            snprintf(payload, sizeof(payload), "{\"macAddress\":\"%s\",\"temperatureC\":%.1f,\"humidityPercent\":%.1f}", mac_address, dht11_sensor.temperature, dht11_sensor.humidity);

            int status = 0;
            esp_err_t err = http_post_json(API_TELEMETRY, payload, &status);
            if (err == ESP_OK) {
                ESP_LOGI(TAG, "HTTP POST done, status: %d", status);
            } else {
                ESP_LOGW(TAG, "HTTP POST error: %s", esp_err_to_name(err));
            }
        }

        vTaskDelay(pdMS_TO_TICKS(1000 * READING_INTERVAL_SEC));
    }
}