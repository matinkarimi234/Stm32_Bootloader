#include "main.h"

extern void Service_Input_Commands(uint8_t* command_Bytes);
extern void Report_To_PC(void);
extern void Code_0x1A(uint8_t* Buf, uint32_t Len);

extern uint8_t rx_buff[8];
extern uint8_t tx_buff[8];