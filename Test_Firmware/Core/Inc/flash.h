/**
 * @file    flash.h
 * @brief   Main app flash utilities – set update flag and reset.
 */
#ifndef FLASH_H_
#define FLASH_H_

#include <stdint.h>

/* Must match the bootloader’s definitions */
#define UPDATE_FLAG_ADDRESS   ((uint32_t)0x0800FC00)    /* Last 1 KB page (64 KB Flash) */
#define UPDATE_FLAG_MAGIC     ((uint32_t)0xDEADBEEF)

void flash_set_update_flag(void);
void flash_system_reset(void);

#endif /* FLASH_H_ */