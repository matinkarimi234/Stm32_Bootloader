#ifndef FLASH_H_
#define FLASH_H_

#include "stm32f1xx_hal.h"
#include <stdint.h>
#include "gpio.h"

/* ---------- Update flag (last 1 KB page, must be excluded from other code) ---------- */
#define UPDATE_FLAG_ADDRESS    ((uint32_t)0x800FC00)
#define UPDATE_FLAG_MAGIC      ((uint32_t)0xDEADBEEF)

/* ---------- Application area ---------- */
#define FLASH_APP_START_ADDRESS  ((uint32_t)0x08008000)   /* 8 KB for bootloader */
#define FLASH_APP_END_ADDRESS    ((uint32_t)0x0800F800)    /* End just before flag page */

/* ---------- Flash geometry (STM32F1 medium density: 64 KB, 1 KB pages) ---------- */
#define FLASH_BANK1_END          ((uint32_t)0x0800FFFF)
#define FLASH_PAGE_SIZE           ((uint32_t)0x400)        /* 1 KB */

/* ---------- Status codes ---------- */
typedef enum {
    FLASH_OK              = 0x00u,
    FLASH_ERROR_SIZE      = 0x01u,
    FLASH_ERROR_WRITE     = 0x02u,
    FLASH_ERROR_READBACK  = 0x04u,
    FLASH_ERROR           = 0xFFu
} flash_status;

/* ---------- Public functions ---------- */
void flash_set_update_flag(void);
void flash_clear_update_flag(void);
uint32_t flash_read_update_flag(void);
void flash_jump_to_app(void);
void flash_system_reset(void);

flash_status flash_erase(uint32_t address);
flash_status flash_write(uint32_t address, uint32_t *data, uint32_t length);
#endif