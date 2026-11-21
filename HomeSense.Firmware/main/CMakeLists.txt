idf_component_register(
    SRCS "main.c" "dht11.c" "wifi_client.c"
    INCLUDE_DIRS "."
    REQUIRES nvs_flash esp_netif esp_event esp_wifi esp_http_client esp_driver_gpio esp_hw_support
)