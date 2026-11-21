#pragma once

#include "esp_err.h"
#include <stdbool.h>
#include <stddef.h>

esp_err_t wifi_connect_sta(const char *ssid, const char *password, int timeout_ms);
bool wifi_is_connected(void);
esp_err_t http_post_json(const char *url, const char *json_payload, int *out_http_status);
esp_err_t get_sta_mac_string(char *out_buf, size_t buf_len);