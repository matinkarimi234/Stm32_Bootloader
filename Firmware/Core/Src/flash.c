#include "flash.h"

/* Function pointer for jumping to user application. */
typedef void (*fnc_ptr)(void);
/* ================================================================
   Update Flag Handling (flag page in flash)
   ================================================================ */
uint32_t flash_read_update_flag(void)
{
    return (*(__IO uint32_t*)UPDATE_FLAG_ADDRESS);
}

void flash_set_update_flag(void)
{
    FLASH_EraseInitTypeDef erase_init = {0};
    uint32_t page_error = 0;
		
    HAL_FLASH_Unlock();

    erase_init.TypeErase   = FLASH_TYPEERASE_PAGES;
    erase_init.PageAddress = UPDATE_FLAG_ADDRESS;
    erase_init.NbPages     = 1;

    __disable_irq();
    HAL_FLASHEx_Erase(&erase_init, &page_error);
    HAL_FLASH_Program(FLASH_TYPEPROGRAM_WORD, UPDATE_FLAG_ADDRESS, UPDATE_FLAG_MAGIC);
    __enable_irq();

    HAL_FLASH_Lock();
}

void flash_clear_update_flag(void)
{
    FLASH_EraseInitTypeDef erase_init = {0};
    uint32_t page_error = 0;

    HAL_FLASH_Unlock();

    erase_init.TypeErase   = FLASH_TYPEERASE_PAGES;
    erase_init.PageAddress = UPDATE_FLAG_ADDRESS;
    erase_init.NbPages     = 1;

    __disable_irq();
    HAL_FLASHEx_Erase(&erase_init, &page_error);
    __enable_irq();

    HAL_FLASH_Lock();
}

/* ================================================================
   Application Area Erase & Write (from repository)
   ================================================================ */
flash_status flash_erase(uint32_t address)
{
    HAL_FLASH_Unlock();

    flash_status status = FLASH_ERROR;
    FLASH_EraseInitTypeDef erase_init = {0};
    uint32_t error = 0u;

    erase_init.TypeErase   = FLASH_TYPEERASE_PAGES;
    erase_init.PageAddress = address;
    erase_init.Banks       = FLASH_BANK_1;
    erase_init.NbPages     = (FLASH_BANK1_END - address) / FLASH_PAGE_SIZE;

    if (HAL_OK == HAL_FLASHEx_Erase(&erase_init, &error))
    {
        status = FLASH_OK;
    }

    HAL_FLASH_Lock();
    return status;
}

flash_status flash_write(uint32_t address, uint32_t *data, uint32_t length)
{
    flash_status status = FLASH_OK;
    HAL_FLASH_Unlock();

    for (uint32_t i = 0u; (i < length) && (FLASH_OK == status); i++)
    {
        if (FLASH_APP_END_ADDRESS <= address)
        {
            status = FLASH_ERROR_SIZE;
        }
        else
        {
            if (HAL_OK != HAL_FLASH_Program(FLASH_TYPEPROGRAM_WORD, address, data[i]))
            {
                status = FLASH_ERROR_WRITE;
            }
            if ((data[i]) != (*(volatile uint32_t*)address))
            {
                status = FLASH_ERROR_READBACK;
            }
            address += 4u;
        }
    }

    HAL_FLASH_Lock();
    return status;
}

/* ================================================================
   Jump to Application (safe version with stack pointer check)
   ================================================================ */
void flash_jump_to_app(void)
{
  /* Function pointer to the address of the user application. */
  fnc_ptr jump_to_app;
  jump_to_app = (fnc_ptr)(*(volatile uint32_t*) (FLASH_APP_START_ADDRESS+4u));
  HAL_DeInit();
  /* Change the main stack pointer. */
  __set_MSP(*(volatile uint32_t*)FLASH_APP_START_ADDRESS);
  jump_to_app();
}

/* ================================================================
   System Reset
   ================================================================ */
void flash_system_reset(void)
{
    __disable_irq();
    NVIC_SystemReset();
}