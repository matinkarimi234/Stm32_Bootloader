/**
 * @file    flash.c
 * @brief   Main application flash operations.
 *          Writes the update flag into a reserved flash page,
 *          then resets the MCU so the bootloader can detect it.
 */

#include "flash.h"
#include "stm32f1xx_hal.h"

/**
  * @brief  Set the update flag in the dedicated flash page.
  * @note   The page is first erased, then the magic word is programmed.
  *         All interrupts are disabled during the operation to prevent
  *         any flash bus accesses (which would stall the CPU).
  */
void flash_set_update_flag(void)
{
    FLASH_EraseInitTypeDef erase_init = {0};
    uint32_t page_error = 0;

    /* Unlock the flash control registers */
    HAL_FLASH_Unlock();

    /* Prepare the erase operation */
    erase_init.TypeErase   = FLASH_TYPEERASE_PAGES;
    erase_init.PageAddress = UPDATE_FLAG_ADDRESS;
    erase_init.NbPages     = 1;

    /* Disable all interrupts before any flash operation */
    __disable_irq();

    /* Erase the flag page */
    HAL_FLASHEx_Erase(&erase_init, &page_error);

    /* Program the magic value into the (now erased) page */
    HAL_FLASH_Program(FLASH_TYPEPROGRAM_WORD, UPDATE_FLAG_ADDRESS, UPDATE_FLAG_MAGIC);

    /* Re-enable interrupts */
    __enable_irq();

    /* Lock the flash control registers */
    HAL_FLASH_Lock();
}

/**
  * @brief  Perform a software system reset.
  * @note   Interrupts are disabled before calling NVIC_SystemReset().
  */
void flash_system_reset(void)
{
    __disable_irq();
    NVIC_SystemReset();
}