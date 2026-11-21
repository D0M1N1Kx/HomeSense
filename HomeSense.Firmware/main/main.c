#include <stdint.h>
#include <stdio.h>
#include "driver/gpio.h"
#include "dht11.h"
#include "freertos/FreeRTOS.h"
#include "freertos/projdefs.h"

#define DHT11_PIN GPIO_NUM_4
#define CONNECTION_TIMEOUT 5

void app_main(void)
{
    dht11_t dht11_sensor;
    dht11_sensor.dht11_pin = DHT11_PIN;

    vTaskDelay(pdMS_TO_TICKS(1000));

    while (1) {
        if (!dht11_read(&dht11_sensor, CONNECTION_TIMEOUT)) {
            printf("Temp: %.1f, Humidity: %.1f\n", dht11_sensor.temperature, dht11_sensor.humidity);
        }

        vTaskDelay(pdMS_TO_TICKS(1000));
    }
}