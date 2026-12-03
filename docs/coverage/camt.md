# camt: Cash Management

377 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `camt.003.001.07` | Get Account | 330 | 2 | 16 |
| ✅ | `camt.003.001.08` **latest** | Get Account | 345 | 3 | 16 |
| ✅ | `camt.004.001.08` | Return Account | 694 | 0 | 46 |
| ✅ | `camt.004.001.09` | Return Account | 694 | 2 | 46 |
| ✅ | `camt.004.001.10` **latest** | Return Account | 728 | 3 | 46 |
| ✅ | `camt.005.001.08` | Get Transaction | 2,000 | 8 | 87 |
| ✅ | `camt.005.001.09` | Get Transaction | 2,000 | 8 | 87 |
| ✅ | `camt.005.001.10` | Get Transaction | 2,003 | 8 | 87 |
| ✅ | `camt.005.001.11` **latest** | Get Transaction | 2,119 | 11 | 87 |
| ✅ | `camt.006.001.08` | Return Transaction | 2,025 | 0 | 113 |
| ✅ | `camt.006.001.09` | Return Transaction | 2,025 | 1 | 113 |
| ✅ | `camt.006.001.10` | Return Transaction | 2,027 | 1 | 113 |
| ✅ | `camt.006.001.11` **latest** | Return Transaction | 2,158 | 7 | 113 |
| ✅ | `camt.007.001.08` | Modify Transaction | 261 | 0 | 13 |
| ✅ | `camt.007.001.09` | Modify Transaction | 263 | 0 | 13 |
| ✅ | `camt.007.001.10` **latest** | Modify Transaction | 280 | 2 | 13 |
| ✅ | `camt.007.002.01` **latest** | Request To Modify Payment | 408 | 0 | 2 |
| ✅ | `camt.008.001.08` | Cancel Transaction | 339 | 0 | 20 |
| ✅ | `camt.008.001.09` | Cancel Transaction | 339 | 1 | 20 |
| ✅ | `camt.008.001.10` | Cancel Transaction | 341 | 1 | 20 |
| ✅ | `camt.008.001.11` **latest** | Cancel Transaction | 363 | 3 | 20 |
| ✅ | `camt.008.002.01` **latest** | Request To Cancel Payment | 26 | 0 | 1 |
| ✅ | `camt.009.001.07` | Get Limit | 326 | 2 | 13 |
| ✅ | `camt.009.001.08` **latest** | Get Limit | 336 | 3 | 13 |
| ✅ | `camt.010.001.08` | Return Limit | 425 | 4 | 24 |
| ✅ | `camt.010.001.09` **latest** | Return Limit | 443 | 4 | 24 |
| ✅ | `camt.011.001.07` | Modify Limit | 518 | 0 | 31 |
| ✅ | `camt.011.001.08` **latest** | Modify Limit | 577 | 5 | 31 |
| ✅ | `camt.012.001.07` | Delete Limit | 256 | 0 | 16 |
| ✅ | `camt.012.001.08` **latest** | Delete Limit | 272 | 2 | 16 |
| ✅ | `camt.013.001.04` **latest** | Get Member | 51 | 0 | 6 |
| ✅ | `camt.014.001.04` | Return Member | 155 | 0 | 13 |
| ✅ | `camt.014.001.05` **latest** | Return Member | 155 | 1 | 13 |
| ✅ | `camt.015.001.04` **latest** | Modify Member | 93 | 1 | 4 |
| ✅ | `camt.016.001.04` **latest** | Get Currency Exchange Rate | 16 | 0 | 1 |
| ✅ | `camt.017.001.04` | Return Currency Exchange Rate | 46 | 0 | 5 |
| ✅ | `camt.017.001.05` **latest** | Return Currency Exchange Rate | 56 | 0 | 5 |
| ✅ | `camt.018.001.05` **latest** | Get Business Day Information | 51 | 0 | 5 |
| ✅ | `camt.019.001.07` **latest** | Return Business Day Information | 95 | 0 | 9 |
| ✅ | `camt.020.001.04` **latest** | Get General Business Information | 27 | 0 | 1 |
| ✅ | `camt.021.001.06` **latest** | Return General Business Information | 41 | 0 | 5 |
| ✅ | `camt.023.001.07` **latest** | Backup Payment | 102 | 0 | 8 |
| ✅ | `camt.024.001.06` | Modify Standing Order | 308 | 1 | 20 |
| ✅ | `camt.024.001.07` | Modify Standing Order | 308 | 4 | 20 |
| ✅ | `camt.024.001.08` **latest** | Modify Standing Order | 320 | 4 | 20 |
| ✅ | `camt.025.001.05` | Receipt | 256 | 0 | 13 |
| ✅ | `camt.025.001.06` | Receipt | 258 | 0 | 13 |
| ✅ | `camt.025.001.07` | Receipt | 275 | 2 | 13 |
| ✅ | `camt.025.001.08` | Receipt | 351 | 3 | 18 |
| ✅ | `camt.025.001.09` **latest** | Receipt | 353 | 4 | 18 |
| ✅ | `camt.026.001.01` | Unable To Apply | 27 | 0 | 0 |
| ✅ | `camt.026.001.03` | Unable To Apply | 311 | 0 | 9 |
| ✅ | `camt.026.001.04` | Unable To Apply | 314 | 0 | 10 |
| ✅ | `camt.026.001.05` | Unable To Apply | 322 | 2 | 12 |
| ✅ | `camt.026.001.06` | Unable To Apply | 3,013 | 22 | 162 |
| ✅ | `camt.026.001.07` | Unable To Apply | 4,298 | 22 | 259 |
| ✅ | `camt.026.001.08` | Unable To Apply | 4,366 | 18 | 273 |
| ✅ | `camt.026.001.09` | Unable To Apply | 4,374 | 40 | 273 |
| ✅ | `camt.026.001.10` **latest** | Unable To Apply | 4,606 | 47 | 273 |
| ✅ | `camt.027.001.01` | Claim Non Receipt | 23 | 0 | 0 |
| ✅ | `camt.027.001.03` | Claim Non Receipt | 420 | 2 | 15 |
| ✅ | `camt.027.001.04` | Claim Non Receipt | 425 | 2 | 16 |
| ✅ | `camt.027.001.05` | Claim Non Receipt | 429 | 2 | 16 |
| ✅ | `camt.027.001.06` | Claim Non Receipt | 3,122 | 22 | 166 |
| ✅ | `camt.027.001.07` | Claim Non Receipt | 4,471 | 22 | 269 |
| ✅ | `camt.027.001.08` | Claim Non Receipt | 4,539 | 18 | 283 |
| ✅ | `camt.027.001.09` | Claim Non Receipt | 4,539 | 42 | 283 |
| ✅ | `camt.027.001.10` **latest** | Claim Non Receipt | 4,779 | 49 | 283 |
| ✅ | `camt.028.001.01` | Additional Payment Information | 592 | 0 | 0 |
| ✅ | `camt.028.001.03` | Additional Payment Information | 1,220 | 17 | 62 |
| ✅ | `camt.028.001.04` | Additional Payment Information | 1,245 | 17 | 65 |
| ✅ | `camt.028.001.05` | Additional Payment Information | 1,393 | 17 | 70 |
| ✅ | `camt.028.001.06` | Additional Payment Information | 1,429 | 17 | 73 |
| ✅ | `camt.028.001.07` | Additional Payment Information | 1,437 | 17 | 73 |
| ✅ | `camt.028.001.08` | Additional Payment Information | 4,248 | 41 | 229 |
| ✅ | `camt.028.001.09` | Additional Payment Information | 6,063 | 41 | 370 |
| ✅ | `camt.028.001.10` | Additional Payment Information | 6,131 | 37 | 384 |
| ✅ | `camt.028.001.11` | Additional Payment Information | 6,161 | 73 | 386 |
| ✅ | `camt.028.001.12` **latest** | Additional Payment Information | 6,461 | 80 | 385 |
| ✅ | `camt.029.001.01` | Resolution Of Investigation | 32 | 0 | 3 |
| ✅ | `camt.029.001.03` | Resolution Of Investigation | 3,122 | 31 | 157 |
| ✅ | `camt.029.001.04` | Resolution Of Investigation | 3,167 | 31 | 162 |
| ✅ | `camt.029.001.05` | Resolution Of Investigation | 3,499 | 31 | 180 |
| ✅ | `camt.029.001.06` | Resolution Of Investigation | 3,571 | 31 | 186 |
| ✅ | `camt.029.001.07` | Resolution Of Investigation | 3,603 | 31 | 190 |
| ✅ | `camt.029.001.08` | Resolution Of Investigation | 6,084 | 41 | 301 |
| ✅ | `camt.029.001.09` | Resolution Of Investigation | 8,799 | 41 | 499 |
| ✅ | `camt.029.001.10` | Resolution Of Investigation | 9,108 | 35 | 547 |
| ✅ | `camt.029.001.11` | Resolution Of Investigation | 9,108 | 77 | 547 |
| ✅ | `camt.029.001.12` | Resolution Of Investigation | 9,123 | 77 | 550 |
| ✅ | `camt.029.001.13` | Resolution Of Investigation | 9,616 | 83 | 547 |
| ✅ | `camt.029.001.14` **latest** | Resolution Of Investigation | 6,538 | 59 | 371 |
| ✅ | `camt.030.001.03` | Notification Of Case Assignment | 446 | 0 | 16 |
| ✅ | `camt.030.001.04` | Notification Of Case Assignment | 449 | 0 | 17 |
| ✅ | `camt.030.001.05` | Notification Of Case Assignment | 679 | 0 | 32 |
| ✅ | `camt.030.001.06` **latest** | Notification Of Case Assignment | 734 | 0 | 32 |
| ✅ | `camt.031.001.01` | Reject Case Assignment | 17 | 0 | 1 |
| ✅ | `camt.031.001.03` | Reject Investigation | 269 | 0 | 10 |
| ✅ | `camt.031.001.04` | Reject Investigation | 272 | 0 | 11 |
| ✅ | `camt.031.001.05` | Reject Investigation | 271 | 0 | 11 |
| ✅ | `camt.031.001.06` | Reject Investigation | 409 | 0 | 20 |
| ✅ | `camt.031.001.07` **latest** | Reject Investigation | 442 | 0 | 20 |
| ✅ | `camt.032.001.02` | Cancel Case Assignment | 267 | 0 | 9 |
| ✅ | `camt.032.001.03` | Cancel Case Assignment | 270 | 0 | 10 |
| ✅ | `camt.032.001.04` | Cancel Case Assignment | 408 | 0 | 19 |
| ✅ | `camt.032.001.05` **latest** | Cancel Case Assignment | 441 | 0 | 19 |
| ✅ | `camt.033.001.01` | Request For Duplicate Instruction | 15 | 0 | 0 |
| ✅ | `camt.033.001.03` | Request For Duplicate | 267 | 0 | 9 |
| ✅ | `camt.033.001.04` | Request For Duplicate | 270 | 0 | 10 |
| ✅ | `camt.033.001.05` | Request For Duplicate | 269 | 0 | 10 |
| ✅ | `camt.033.001.06` | Request For Duplicate | 407 | 0 | 19 |
| ✅ | `camt.033.001.07` **latest** | Request For Duplicate | 440 | 0 | 19 |
| ✅ | `camt.034.001.03` | Duplicate | 273 | 0 | 9 |
| ✅ | `camt.034.001.04` | Duplicate | 276 | 0 | 10 |
| ✅ | `camt.034.001.05` | Duplicate | 275 | 0 | 10 |
| ✅ | `camt.034.001.06` | Duplicate | 413 | 0 | 19 |
| ✅ | `camt.034.001.07` **latest** | Duplicate | 446 | 0 | 19 |
| ✅ | `camt.035.001.02` | Proprietary Format Investigation | 273 | 0 | 9 |
| ✅ | `camt.035.001.03` | Proprietary Format Investigation | 276 | 0 | 10 |
| ✅ | `camt.035.001.04` | Proprietary Format Investigation | 275 | 0 | 10 |
| ✅ | `camt.035.001.05` | Proprietary Format Investigation | 413 | 0 | 19 |
| ✅ | `camt.035.001.06` **latest** | Proprietary Format Investigation | 446 | 0 | 19 |
| ✅ | `camt.036.001.02` | Debit Authorisation Response | 274 | 0 | 9 |
| ✅ | `camt.036.001.03` | Debit Authorisation Response | 277 | 0 | 10 |
| ✅ | `camt.036.001.04` | Debit Authorisation Response | 276 | 0 | 10 |
| ✅ | `camt.036.001.05` | Debit Authorisation Response | 414 | 0 | 19 |
| ✅ | `camt.036.001.06` **latest** | Debit Authorisation Response | 447 | 0 | 19 |
| ✅ | `camt.037.001.03` | Debit Authorisation Request | 312 | 0 | 10 |
| ✅ | `camt.037.001.04` | Debit Authorisation Request | 315 | 0 | 11 |
| ✅ | `camt.037.001.05` | Debit Authorisation Request | 319 | 0 | 11 |
| ✅ | `camt.037.001.06` | Debit Authorisation Request | 3,010 | 20 | 161 |
| ✅ | `camt.037.001.07` | Debit Authorisation Request | 4,295 | 20 | 258 |
| ✅ | `camt.037.001.08` | Debit Authorisation Request | 4,363 | 16 | 272 |
| ✅ | `camt.037.001.09` | Debit Authorisation Request | 4,363 | 38 | 272 |
| ✅ | `camt.037.001.10` **latest** | Debit Authorisation Request | 4,595 | 45 | 272 |
| ✅ | `camt.038.001.01` | Case Status Report Request | 15 | 0 | 0 |
| ✅ | `camt.038.001.02` | Case Status Report Request | 267 | 0 | 9 |
| ✅ | `camt.038.001.03` | Case Status Report Request | 270 | 0 | 10 |
| ✅ | `camt.038.001.04` | Case Status Report Request | 408 | 0 | 19 |
| ✅ | `camt.038.001.05` **latest** | Case Status Report Request | 441 | 0 | 19 |
| ✅ | `camt.039.001.01` | Case Status Report | 29 | 0 | 1 |
| ✅ | `camt.039.001.03` | Case Status Report | 448 | 0 | 16 |
| ✅ | `camt.039.001.04` | Case Status Report | 451 | 0 | 17 |
| ✅ | `camt.039.001.05` | Case Status Report | 681 | 0 | 32 |
| ✅ | `camt.039.001.06` **latest** | Case Status Report | 736 | 0 | 32 |
| ✅ | `camt.040.001.02` | Fund Estimated Cash Forecast Report | 145 | 1 | 2 |
| ✅ | `camt.040.001.03` | Fund Estimated Cash Forecast Report | 179 | 1 | 3 |
| ✅ | `camt.040.001.04` **latest** | Fund Estimated Cash Forecast Report | 275 | 11 | 5 |
| ✅ | `camt.041.001.02` | Fund Confirmed Cash Forecast Report | 144 | 1 | 2 |
| ✅ | `camt.041.001.03` | Fund Confirmed Cash Forecast Report | 178 | 1 | 3 |
| ✅ | `camt.041.001.04` **latest** | Fund Confirmed Cash Forecast Report | 275 | 11 | 5 |
| ✅ | `camt.042.001.02` | Fund Detailed Estimated Cash Forecast Report | 237 | 7 | 10 |
| ✅ | `camt.042.001.03` | Fund Detailed Estimated Cash Forecast Report | 521 | 2 | 39 |
| ✅ | `camt.042.001.04` **latest** | Fund Detailed Estimated Cash Forecast Report | 944 | 22 | 40 |
| ✅ | `camt.043.001.02` | Fund Detailed Confirmed Cash Forecast Report | 236 | 7 | 10 |
| ✅ | `camt.043.001.03` | Fund Detailed Confirmed Cash Forecast Report | 520 | 2 | 39 |
| ✅ | `camt.043.001.04` **latest** | Fund Detailed Confirmed Cash Forecast Report | 944 | 22 | 40 |
| ✅ | `camt.044.001.01` | Fund Confirmed Cash Forecast Report Cancellation | 145 | 1 | 2 |
| ✅ | `camt.044.001.02` | Fund Confirmed Cash Forecast Report Cancellation | 178 | 1 | 3 |
| ✅ | `camt.044.001.03` **latest** | Fund Confirmed Cash Forecast Report Cancellation | 275 | 11 | 5 |
| ✅ | `camt.045.001.01` | Fund Detailed Confirmed Cash Forecast Report Cancellation | 237 | 7 | 10 |
| ✅ | `camt.045.001.02` | Fund Detailed Confirmed Cash Forecast Report Cancellation | 520 | 2 | 39 |
| ✅ | `camt.045.001.03` **latest** | Fund Detailed Confirmed Cash Forecast Report Cancellation | 944 | 22 | 40 |
| ✅ | `camt.046.001.05` | Get Reservation | 108 | 0 | 8 |
| ✅ | `camt.046.001.06` | Get Reservation | 114 | 0 | 10 |
| ✅ | `camt.046.001.07` | Get Reservation | 127 | 0 | 10 |
| ✅ | `camt.046.001.08` **latest** | Get Reservation | 133 | 1 | 10 |
| ✅ | `camt.047.001.06` | Return Reservation | 261 | 0 | 20 |
| ✅ | `camt.047.001.07` | Return Reservation | 261 | 0 | 20 |
| ✅ | `camt.047.001.08` **latest** | Return Reservation | 271 | 0 | 20 |
| ✅ | `camt.048.001.05` | Modify Reservation | 205 | 0 | 13 |
| ✅ | `camt.048.001.06` | Modify Reservation | 205 | 0 | 13 |
| ✅ | `camt.048.001.07` **latest** | Modify Reservation | 215 | 0 | 13 |
| ✅ | `camt.049.001.05` | Delete Reservation | 98 | 0 | 7 |
| ✅ | `camt.049.001.06` | Delete Reservation | 98 | 0 | 7 |
| ✅ | `camt.049.001.07` **latest** | Delete Reservation | 102 | 0 | 7 |
| ✅ | `camt.050.001.05` | Liquidity Credit Transfer | 203 | 1 | 13 |
| ✅ | `camt.050.001.06` | Liquidity Credit Transfer | 203 | 3 | 13 |
| ✅ | `camt.050.001.07` **latest** | Liquidity Credit Transfer | 211 | 3 | 13 |
| ✅ | `camt.051.001.05` | Liquidity Debit Transfer | 203 | 1 | 13 |
| ✅ | `camt.051.001.06` | Liquidity Debit Transfer | 203 | 3 | 13 |
| ✅ | `camt.051.001.07` **latest** | Liquidity Debit Transfer | 211 | 3 | 13 |
| ✅ | `camt.052.001.01` | Bank To Customer Account Report | 2,064 | 12 | 27 |
| ✅ | `camt.052.001.02` | Bank To Customer Account Report | 1,764 | 6 | 73 |
| ✅ | `camt.052.001.03` | Bank To Customer Account Report | 1,965 | 11 | 84 |
| ✅ | `camt.052.001.04` | Bank To Customer Account Report | 1,974 | 11 | 88 |
| ✅ | `camt.052.001.05` | Bank To Customer Account Report | 2,170 | 11 | 101 |
| ✅ | `camt.052.001.06` | Bank To Customer Account Report | 2,210 | 11 | 103 |
| ✅ | `camt.052.001.07` | Bank To Customer Account Report | 2,624 | 11 | 112 |
| ✅ | `camt.052.001.08` | Bank To Customer Account Report | 3,525 | 11 | 177 |
| ✅ | `camt.052.001.09` | Bank To Customer Account Report | 3,525 | 17 | 177 |
| ✅ | `camt.052.001.10` | Bank To Customer Account Report | 3,541 | 18 | 180 |
| ✅ | `camt.052.001.11` | Bank To Customer Account Report | 3,551 | 18 | 180 |
| ✅ | `camt.052.001.12` | Bank To Customer Account Report | 3,712 | 18 | 179 |
| ✅ | `camt.052.001.13` | Bank To Customer Account Report | 3,781 | 19 | 185 |
| ✅ | `camt.052.001.14` **latest** | Bank To Customer Account Report | 3,788 | 19 | 185 |
| ✅ | `camt.053.001.01` | Bank To Customer Statement | 2,065 | 12 | 27 |
| ✅ | `camt.053.001.02` | Bank To Customer Statement | 1,765 | 6 | 73 |
| ✅ | `camt.053.001.03` | Bank To Customer Statement | 1,962 | 11 | 84 |
| ✅ | `camt.053.001.04` | Bank To Customer Statement | 1,971 | 11 | 88 |
| ✅ | `camt.053.001.05` | Bank To Customer Statement | 2,171 | 11 | 101 |
| ✅ | `camt.053.001.06` | Bank To Customer Statement | 2,211 | 11 | 103 |
| ✅ | `camt.053.001.07` | Bank To Customer Statement | 2,625 | 11 | 112 |
| ✅ | `camt.053.001.08` | Bank To Customer Statement | 3,526 | 11 | 177 |
| ✅ | `camt.053.001.09` | Bank To Customer Statement | 3,526 | 17 | 177 |
| ✅ | `camt.053.001.10` | Bank To Customer Statement | 3,542 | 18 | 180 |
| ✅ | `camt.053.001.11` | Bank To Customer Statement | 3,552 | 18 | 180 |
| ✅ | `camt.053.001.12` | Bank To Customer Statement | 3,713 | 18 | 179 |
| ✅ | `camt.053.001.13` | Bank To Customer Statement | 3,782 | 19 | 185 |
| ✅ | `camt.053.001.14` **latest** | Bank To Customer Statement | 3,789 | 19 | 185 |
| ✅ | `camt.054.001.01` | Bank To Customer Debit Credit Notification | 1,993 | 11 | 23 |
| ✅ | `camt.054.001.02` | Bank To Customer Debit Credit Notification | 1,730 | 5 | 69 |
| ✅ | `camt.054.001.03` | Bank To Customer Debit Credit Notification | 1,927 | 10 | 80 |
| ✅ | `camt.054.001.04` | Bank To Customer Debit Credit Notification | 1,936 | 10 | 84 |
| ✅ | `camt.054.001.05` | Bank To Customer Debit Credit Notification | 2,136 | 10 | 97 |
| ✅ | `camt.054.001.06` | Bank To Customer Debit Credit Notification | 2,175 | 10 | 99 |
| ✅ | `camt.054.001.07` | Bank To Customer Debit Credit Notification | 2,579 | 10 | 108 |
| ✅ | `camt.054.001.08` | Bank To Customer Debit Credit Notification | 3,480 | 10 | 173 |
| ✅ | `camt.054.001.09` | Bank To Customer Debit Credit Notification | 3,480 | 16 | 173 |
| ✅ | `camt.054.001.10` | Bank To Customer Debit Credit Notification | 3,496 | 17 | 176 |
| ✅ | `camt.054.001.11` | Bank To Customer Debit Credit Notification | 3,506 | 17 | 176 |
| ✅ | `camt.054.001.12` | Bank To Customer Debit Credit Notification | 3,667 | 17 | 175 |
| ✅ | `camt.054.001.13` | Bank To Customer Debit Credit Notification | 3,736 | 18 | 181 |
| ✅ | `camt.054.001.14` **latest** | Bank To Customer Debit Credit Notification | 3,743 | 18 | 181 |
| ✅ | `camt.055.001.01` | Customer Payment Cancellation Request | 1,659 | 22 | 81 |
| ✅ | `camt.055.001.02` | Customer Payment Cancellation Request | 1,683 | 22 | 84 |
| ✅ | `camt.055.001.03` | Customer Payment Cancellation Request | 1,686 | 22 | 86 |
| ✅ | `camt.055.001.04` | Customer Payment Cancellation Request | 1,852 | 22 | 95 |
| ✅ | `camt.055.001.05` | Customer Payment Cancellation Request | 1,888 | 22 | 98 |
| ✅ | `camt.055.001.06` | Customer Payment Cancellation Request | 1,904 | 22 | 100 |
| ✅ | `camt.055.001.07` | Customer Payment Cancellation Request | 2,076 | 22 | 105 |
| ✅ | `camt.055.001.08` | Customer Payment Cancellation Request | 2,985 | 22 | 170 |
| ✅ | `camt.055.001.09` | Customer Payment Cancellation Request | 3,019 | 20 | 177 |
| ✅ | `camt.055.001.10` | Customer Payment Cancellation Request | 3,019 | 31 | 177 |
| ✅ | `camt.055.001.11` | Customer Payment Cancellation Request | 3,019 | 31 | 177 |
| ✅ | `camt.055.001.12` | Customer Payment Cancellation Request | 3,193 | 33 | 176 |
| ✅ | `camt.055.001.13` **latest** | Customer Payment Cancellation Request | 3,197 | 33 | 176 |
| ✅ | `camt.056.001.01` | FI To FI Payment Cancellation Request | 1,594 | 17 | 77 |
| ✅ | `camt.056.001.02` | FI To FI Payment Cancellation Request | 1,618 | 17 | 80 |
| ✅ | `camt.056.001.03` | FI To FI Payment Cancellation Request | 1,621 | 17 | 82 |
| ✅ | `camt.056.001.04` | FI To FI Payment Cancellation Request | 1,787 | 17 | 91 |
| ✅ | `camt.056.001.05` | FI To FI Payment Cancellation Request | 1,823 | 17 | 94 |
| ✅ | `camt.056.001.06` | FI To FI Payment Cancellation Request | 1,835 | 17 | 96 |
| ✅ | `camt.056.001.07` | FI To FI Payment Cancellation Request | 2,007 | 17 | 101 |
| ✅ | `camt.056.001.08` | FI To FI Payment Cancellation Request | 2,902 | 17 | 166 |
| ✅ | `camt.056.001.09` | FI To FI Payment Cancellation Request | 2,936 | 15 | 173 |
| ✅ | `camt.056.001.10` | FI To FI Payment Cancellation Request | 2,936 | 26 | 173 |
| ✅ | `camt.056.001.11` | FI To FI Payment Cancellation Request | 3,102 | 28 | 172 |
| ✅ | `camt.056.001.12` **latest** | FI To FI Payment Cancellation Request | 3,106 | 28 | 172 |
| ✅ | `camt.057.001.02` | Notification To Receive | 909 | 14 | 36 |
| ✅ | `camt.057.001.03` | Notification To Receive | 926 | 14 | 39 |
| ✅ | `camt.057.001.04` | Notification To Receive | 1,074 | 14 | 45 |
| ✅ | `camt.057.001.05` | Notification To Receive | 1,110 | 14 | 48 |
| ✅ | `camt.057.001.06` | Notification To Receive | 1,613 | 14 | 84 |
| ✅ | `camt.057.001.07` | Notification To Receive | 1,613 | 18 | 84 |
| ✅ | `camt.057.001.08` | Notification To Receive | 1,752 | 19 | 88 |
| ✅ | `camt.057.001.09` **latest** | Notification To Receive | 1,758 | 19 | 88 |
| ✅ | `camt.058.001.02` | Notification To Receive Cancellation Advice | 912 | 13 | 36 |
| ✅ | `camt.058.001.03` | Notification To Receive Cancellation Advice | 929 | 13 | 39 |
| ✅ | `camt.058.001.04` | Notification To Receive Cancellation Advice | 1,077 | 13 | 45 |
| ✅ | `camt.058.001.05` | Notification To Receive Cancellation Advice | 1,113 | 13 | 48 |
| ✅ | `camt.058.001.06` | Notification To Receive Cancellation Advice | 1,616 | 13 | 84 |
| ✅ | `camt.058.001.07` | Notification To Receive Cancellation Advice | 1,616 | 17 | 84 |
| ✅ | `camt.058.001.08` | Notification To Receive Cancellation Advice | 1,685 | 17 | 87 |
| ✅ | `camt.058.001.09` | Notification To Receive Cancellation Advice | 1,773 | 17 | 86 |
| ✅ | `camt.058.001.10` **latest** | Notification To Receive Cancellation Advice | 1,777 | 17 | 86 |
| ✅ | `camt.059.001.02` | Notification To Receive Status Report | 914 | 12 | 38 |
| ✅ | `camt.059.001.03` | Notification To Receive Status Report | 931 | 12 | 41 |
| ✅ | `camt.059.001.04` | Notification To Receive Status Report | 1,079 | 12 | 47 |
| ✅ | `camt.059.001.05` | Notification To Receive Status Report | 1,115 | 12 | 50 |
| ✅ | `camt.059.001.06` | Notification To Receive Status Report | 1,618 | 12 | 86 |
| ✅ | `camt.059.001.07` | Notification To Receive Status Report | 1,618 | 16 | 86 |
| ✅ | `camt.059.001.08` | Notification To Receive Status Report | 1,701 | 16 | 85 |
| ✅ | `camt.059.001.09` **latest** | Notification To Receive Status Report | 1,705 | 16 | 85 |
| ✅ | `camt.060.001.02` | Account Reporting Request | 261 | 0 | 15 |
| ✅ | `camt.060.001.03` | Account Reporting Request | 265 | 0 | 16 |
| ✅ | `camt.060.001.04` | Account Reporting Request | 281 | 0 | 16 |
| ✅ | `camt.060.001.05` | Account Reporting Request | 405 | 0 | 25 |
| ✅ | `camt.060.001.06` | Account Reporting Request | 405 | 1 | 25 |
| ✅ | `camt.060.001.07` **latest** | Account Reporting Request | 431 | 1 | 25 |
| ✅ | `camt.061.001.01` | Pay In Call | 34 | 0 | 1 |
| ✅ | `camt.061.001.02` **latest** | Pay In Call | 51 | 0 | 3 |
| ✅ | `camt.062.001.02` | Pay In Schedule | 53 | 0 | 1 |
| ✅ | `camt.062.001.03` **latest** | Pay In Schedule | 70 | 0 | 3 |
| ✅ | `camt.063.001.01` | Pay In Schedule Confirmation | 6 | 0 | 0 |
| ✅ | `camt.063.001.02` **latest** | Pay In Event Acknowledgement | 12 | 0 | 1 |
| ✅ | `camt.064.001.01` **latest** | Limit Utilisation Journal Query | 89 | 0 | 2 |
| ✅ | `camt.065.001.01` **latest** | Limit Utilisation Journal Report | 169 | 0 | 9 |
| ✅ | `camt.066.001.01` | Intra Balance Movement Instruction | 327 | 2 | 10 |
| ✅ | `camt.066.001.02` **latest** | Intra Balance Movement Instruction | 330 | 3 | 10 |
| ✅ | `camt.067.001.01` | Intra Balance Movement Status Advice | 379 | 4 | 22 |
| ✅ | `camt.067.001.02` **latest** | Intra Balance Movement Status Advice | 383 | 5 | 22 |
| ✅ | `camt.068.001.01` | Intra Balance Movement Confirmation | 287 | 0 | 9 |
| ✅ | `camt.068.001.02` **latest** | Intra Balance Movement Confirmation | 291 | 1 | 9 |
| ✅ | `camt.069.001.03` | Get Standing Order | 224 | 0 | 13 |
| ✅ | `camt.069.001.04` | Get Standing Order | 224 | 1 | 13 |
| ✅ | `camt.069.001.05` **latest** | Get Standing Order | 234 | 2 | 13 |
| ✅ | `camt.070.001.04` | Return Standing Order | 504 | 0 | 32 |
| ✅ | `camt.070.001.05` | Return Standing Order | 504 | 3 | 32 |
| ✅ | `camt.070.001.06` **latest** | Return Standing Order | 528 | 3 | 32 |
| ✅ | `camt.071.001.03` | Delete Standing Order | 192 | 0 | 13 |
| ✅ | `camt.071.001.04` | Delete Standing Order | 192 | 2 | 13 |
| ✅ | `camt.071.001.05` **latest** | Delete Standing Order | 202 | 2 | 13 |
| ✅ | `camt.072.001.01` | Intra Balance Movement Modification Request | 346 | 3 | 12 |
| ✅ | `camt.072.001.02` **latest** | Intra Balance Movement Modification Request | 350 | 4 | 12 |
| ✅ | `camt.073.001.01` | Intra Balance Movement Modification Request Status Advice | 429 | 4 | 22 |
| ✅ | `camt.073.001.02` **latest** | Intra Balance Movement Modification Request Status Advice | 432 | 5 | 22 |
| ✅ | `camt.074.001.01` | Intra Balance Movement Cancellation Request | 281 | 2 | 9 |
| ✅ | `camt.074.001.02` **latest** | Intra Balance Movement Cancellation Request | 285 | 3 | 9 |
| ✅ | `camt.075.001.01` | Intra Balance Movement Cancellation Request Status Advice | 371 | 3 | 21 |
| ✅ | `camt.075.001.02` **latest** | Intra Balance Movement Cancellation Request Status Advice | 374 | 4 | 21 |
| ✅ | `camt.076.001.01` **latest** | Billing Report Request | 95 | 0 | 5 |
| ✅ | `camt.077.001.01` **latest** | Billing Report | 830 | 0 | 27 |
| ✅ | `camt.078.001.01` | Intra Balance Movement Query | 495 | 2 | 10 |
| ✅ | `camt.078.001.02` **latest** | Intra Balance Movement Query | 499 | 2 | 10 |
| ✅ | `camt.079.001.01` | Intra Balance Movement Query Response | 761 | 10 | 44 |
| ✅ | `camt.079.001.02` **latest** | Intra Balance Movement Query Response | 774 | 14 | 46 |
| ✅ | `camt.080.001.01` | Intra Balance Movement Modification Query | 268 | 0 | 7 |
| ✅ | `camt.080.001.02` **latest** | Intra Balance Movement Modification Query | 272 | 0 | 7 |
| ✅ | `camt.081.001.01` | Intra Balance Movement Modification Report | 699 | 10 | 41 |
| ✅ | `camt.081.001.02` **latest** | Intra Balance Movement Modification Report | 710 | 12 | 45 |
| ✅ | `camt.082.001.01` | Intra Balance Movement Cancellation Query | 268 | 0 | 7 |
| ✅ | `camt.082.001.02` **latest** | Intra Balance Movement Cancellation Query | 272 | 0 | 7 |
| ✅ | `camt.083.001.01` | Intra Balance Movement Cancellation Report | 646 | 9 | 42 |
| ✅ | `camt.083.001.02` **latest** | Intra Balance Movement Cancellation Report | 659 | 13 | 44 |
| ✅ | `camt.084.001.01` | Intra Balance Movement Posting Report | 431 | 3 | 13 |
| ✅ | `camt.084.001.02` **latest** | Intra Balance Movement Posting Report | 435 | 4 | 13 |
| ✅ | `camt.085.001.01` | Intra Balance Movement Pending Report | 592 | 8 | 33 |
| ✅ | `camt.085.001.02` **latest** | Intra Balance Movement Pending Report | 596 | 9 | 33 |
| ✅ | `camt.086.001.01` | Bank Services Billing Statement | 676 | 1 | 26 |
| ✅ | `camt.086.001.02` | Bank Services Billing Statement | 689 | 2 | 27 |
| ✅ | `camt.086.001.03` | Bank Services Billing Statement | 797 | 2 | 35 |
| ✅ | `camt.086.001.04` | Bank Services Billing Statement | 797 | 4 | 35 |
| ✅ | `camt.086.001.05` **latest** | Bank Services Billing Statement | 819 | 4 | 35 |
| ✅ | `camt.087.001.01` | Request To Modify Payment | 836 | 2 | 44 |
| ✅ | `camt.087.001.02` | Request To Modify Payment | 984 | 2 | 49 |
| ✅ | `camt.087.001.03` | Request To Modify Payment | 1,020 | 2 | 52 |
| ✅ | `camt.087.001.04` | Request To Modify Payment | 1,028 | 2 | 52 |
| ✅ | `camt.087.001.05` | Request To Modify Payment | 3,721 | 22 | 202 |
| ✅ | `camt.087.001.06` | Request To Modify Payment | 5,256 | 22 | 317 |
| ✅ | `camt.087.001.07` | Request To Modify Payment | 5,324 | 18 | 331 |
| ✅ | `camt.087.001.08` | Request To Modify Payment | 5,354 | 46 | 333 |
| ✅ | `camt.087.001.09` **latest** | Request To Modify Payment | 5,618 | 53 | 332 |
| ✅ | `camt.088.001.01` | Net Report | 331 | 1 | 14 |
| ✅ | `camt.088.001.02` | Net Report | 331 | 1 | 14 |
| ✅ | `camt.088.001.03` | Net Report | 332 | 1 | 14 |
| ✅ | `camt.088.001.04` **latest** | Net Report | 344 | 2 | 14 |
| ✅ | `camt.101.001.01` | Create Limit | 182 | 2 | 10 |
| ✅ | `camt.101.001.02` **latest** | Create Limit | 190 | 2 | 10 |
| ✅ | `camt.102.001.01` | Create Standing Order | 307 | 0 | 20 |
| ✅ | `camt.102.001.02` | Create Standing Order | 308 | 4 | 20 |
| ✅ | `camt.102.001.03` **latest** | Create Standing Order | 320 | 4 | 20 |
| ✅ | `camt.103.001.01` | Create Reservation | 113 | 0 | 7 |
| ✅ | `camt.103.001.02` | Create Reservation | 113 | 0 | 7 |
| ✅ | `camt.103.001.03` **latest** | Create Reservation | 117 | 0 | 7 |
| ✅ | `camt.104.001.01` **latest** | Create Member | 92 | 0 | 4 |
| ✅ | `camt.105.001.01` | Charges Payment Notification | 233 | 2 | 14 |
| ✅ | `camt.105.001.02` | Charges Payment Notification | 1,300 | 19 | 70 |
| ✅ | `camt.105.001.03` **latest** | Charges Payment Notification | 1,573 | 22 | 88 |
| ✅ | `camt.106.001.01` | Charges Payment Request | 232 | 2 | 14 |
| ✅ | `camt.106.001.02` | Charges Payment Request | 1,300 | 19 | 70 |
| ✅ | `camt.106.001.03` **latest** | Charges Payment Request | 2,334 | 31 | 136 |
| ✅ | `camt.107.001.01` | Cheque Presentment Notification | 291 | 3 | 19 |
| ✅ | `camt.107.001.02` **latest** | Cheque Presentment Notification | 305 | 3 | 19 |
| ✅ | `camt.108.001.01` | Cheque Cancellation Or Stop Request | 211 | 2 | 13 |
| ✅ | `camt.108.001.02` **latest** | Cheque Cancellation Or Stop Request | 220 | 2 | 13 |
| ✅ | `camt.109.001.01` | Cheque Cancellation Or Stop Report | 212 | 2 | 13 |
| ✅ | `camt.109.001.02` **latest** | Cheque Cancellation Or Stop Report | 221 | 2 | 13 |
| ✅ | `camt.110.001.01` | Investigation Request | 4,886 | 49 | 305 |
| ✅ | `camt.110.001.02` **latest** | Investigation Request | 4,894 | 53 | 305 |
| ✅ | `camt.111.001.01` | Investigation Response | 6,056 | 51 | 363 |
| ✅ | `camt.111.001.02` | Investigation Response | 6,055 | 51 | 363 |
| ✅ | `camt.111.001.03` **latest** | Investigation Response | 6,064 | 55 | 363 |
| ✅ | `camt.113.001.01` **latest** | Cash Deposit Request | 545 | 1 | 23 |
| ✅ | `camt.114.001.01` **latest** | Cash Withdrawal Request | 569 | 1 | 24 |
| ✅ | `camt.115.001.01` **latest** | Cash Deposit Or Withdrawal Status Update | 186 | 2 | 6 |
| ✅ | `camt.116.001.01` **latest** | Cash Deposit Or Withdrawal Cancellation Request | 96 | 0 | 5 |

[All areas](../MessageCoverage.md)
