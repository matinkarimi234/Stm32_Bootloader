#include "main.h"
uint32_t com_Counter = 0;
uint8_t rx_buff[8];
uint8_t tx_buff[8];
void Service_Input_Commands(uint8_t* command_Bytes);

void Code_0x1A(uint8_t* Buf, uint32_t Len);


void Service_Input_Commands(uint8_t* command_Bytes)
{	
	switch (command_Bytes[0])
	{
		case 0x01: //No operation just for checking communication
      
			 
			break;
		case 0x04:
			flash_set_update_flag();
      flash_system_reset();
			break;



	}	
}

void Report_To_PC(void)
{
	com_Counter++;
	uint32_t cs_tx = 0;
	
	tx_buff[1] = com_Counter;
	
	for(int i = 0; i < 7; i++)
	{
		cs_tx += tx_buff[i];
	}
  tx_buff[7] = cs_tx;
	
//	Code_0x1A(tx_buff,8);
	CDC_Transmit_FS(tx_buff, 8);
	 
	//HAL_UART_Transmit_IT(&huart1, tx_buff, 56); 
}

void Clear_All_Buffers()
{
	for(int i = 0; i<56; i ++)
	{
		tx_buff[i] = 0x00;
	}
}
	
void Code_0x1A(uint8_t* Buf, uint32_t Len)
{
	int  Code_Byte = 0;
	int  codeIndex = 0;
	uint32_t  n = 0;
	uint32_t  loopCount = Len/8;
	int nx8 = 0 ;
	
	
// 		This coding sets a Code Byte in the form abc0 defg with the following dataPack sequence
//		CODE_0_6	| code_byte6	| code_byte5	| code_byte4	|	0	| code_byte3 |	code_byte2 |	code_byte1 |	code_byte0		0x1A never happens									
//		byte0										
//		byte1										
//		byte2										
//		byte3										
//		byte4										
//		byte5										
//		byte6	
	
	
	// Code 0x1A for normal command data (8 bytes) -----------------------------------------------------------------------------
	for( n = 0 ; n < loopCount ; n++)
	{
		nx8 = n * 8 ;
		
		Buf[nx8] = 0;
		for(codeIndex = 0 ; codeIndex < 8 ; codeIndex++)
		{
			if(Buf[nx8 + codeIndex + 1] == 0x1A)
			{
				
				Buf[nx8] |= 0x01 << codeIndex ;
				Buf[nx8+ codeIndex + 1] = 0xA1 ; //  this is replaced to 0x1A to help finding this code

			}
		}

		 //Shift high nibble of code byte one bit to left to clear bit position 4 to 0, this avoids occurence of 0x1A in code byte itself
		 
		 Code_Byte = (0xF0 & Buf[nx8]) << 1;
		 Buf[nx8] = (0x0F & Buf[nx8]) | Code_Byte;
	}
}
