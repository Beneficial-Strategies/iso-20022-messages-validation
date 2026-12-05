# camt: Cash Management

377 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `camt.003.001.07` | Get Account | 345 | 2 | 2 | 0 |
| ✅ | `camt.003.001.08` **latest** | Get Account | 360 | 3 | 2 | 0 |
| ✅ | `camt.004.001.08` | Return Account | 739 | 0 | 1 | 0 |
| ✅ | `camt.004.001.09` | Return Account | 739 | 2 | 3 | 0 |
| ✅ | `camt.004.001.10` **latest** | Return Account | 773 | 3 | 3 | 0 |
| ✅ | `camt.005.001.08` | Get Transaction | 2,086 | 8 | 1 | 0 |
| ✅ | `camt.005.001.09` | Get Transaction | 2,086 | 8 | 1 | 0 |
| ✅ | `camt.005.001.10` | Get Transaction | 2,089 | 8 | 1 | 0 |
| ✅ | `camt.005.001.11` **latest** | Get Transaction | 2,205 | 11 | 1 | 0 |
| ✅ | `camt.006.001.08` | Return Transaction | 2,137 | 0 | 3 | 0 |
| ✅ | `camt.006.001.09` | Return Transaction | 2,137 | 1 | 4 | 0 |
| ✅ | `camt.006.001.10` | Return Transaction | 2,139 | 1 | 4 | 0 |
| ✅ | `camt.006.001.11` **latest** | Return Transaction | 2,270 | 7 | 5 | 0 |
| ✅ | `camt.007.001.08` | Modify Transaction | 273 | 0 | 1 | 0 |
| ✅ | `camt.007.001.09` | Modify Transaction | 275 | 0 | 1 | 0 |
| ✅ | `camt.007.001.10` **latest** | Modify Transaction | 292 | 2 | 1 | 0 |
| ✅ | `camt.007.002.01` **latest** | Request To Modify Payment | 410 | 0 | 0 | 0 |
| ✅ | `camt.008.001.08` | Cancel Transaction | 358 | 0 | 1 | 0 |
| ✅ | `camt.008.001.09` | Cancel Transaction | 358 | 1 | 2 | 0 |
| ✅ | `camt.008.001.10` | Cancel Transaction | 360 | 1 | 2 | 0 |
| ✅ | `camt.008.001.11` **latest** | Cancel Transaction | 382 | 3 | 2 | 0 |
| ✅ | `camt.008.002.01` **latest** | Request To Cancel Payment | 27 | 0 | 0 | 0 |
| ✅ | `camt.009.001.07` | Get Limit | 338 | 2 | 1 | 0 |
| ✅ | `camt.009.001.08` **latest** | Get Limit | 348 | 3 | 2 | 0 |
| ✅ | `camt.010.001.08` | Return Limit | 448 | 4 | 1 | 0 |
| ✅ | `camt.010.001.09` **latest** | Return Limit | 466 | 4 | 1 | 0 |
| ✅ | `camt.011.001.07` | Modify Limit | 548 | 0 | 1 | 0 |
| ✅ | `camt.011.001.08` **latest** | Modify Limit | 607 | 5 | 1 | 0 |
| ✅ | `camt.012.001.07` | Delete Limit | 271 | 0 | 1 | 0 |
| ✅ | `camt.012.001.08` **latest** | Delete Limit | 287 | 2 | 1 | 0 |
| ✅ | `camt.013.001.04` **latest** | Get Member | 56 | 0 | 1 | 0 |
| ✅ | `camt.014.001.04` | Return Member | 167 | 0 | 1 | 0 |
| ✅ | `camt.014.001.05` **latest** | Return Member | 167 | 1 | 2 | 0 |
| ✅ | `camt.015.001.04` **latest** | Modify Member | 96 | 1 | 1 | 0 |
| ✅ | `camt.016.001.04` **latest** | Get Currency Exchange Rate | 16 | 0 | 1 | 0 |
| ✅ | `camt.017.001.04` | Return Currency Exchange Rate | 50 | 0 | 1 | 0 |
| ✅ | `camt.017.001.05` **latest** | Return Currency Exchange Rate | 60 | 0 | 1 | 0 |
| ✅ | `camt.018.001.05` **latest** | Get Business Day Information | 55 | 0 | 1 | 0 |
| ✅ | `camt.019.001.07` **latest** | Return Business Day Information | 103 | 0 | 1 | 0 |
| ✅ | `camt.020.001.04` **latest** | Get General Business Information | 27 | 0 | 1 | 0 |
| ✅ | `camt.021.001.06` **latest** | Return General Business Information | 45 | 0 | 1 | 0 |
| ✅ | `camt.023.001.07` **latest** | Backup Payment | 109 | 0 | 1 | 0 |
| ✅ | `camt.024.001.06` | Modify Standing Order | 327 | 1 | 1 | 0 |
| ✅ | `camt.024.001.07` | Modify Standing Order | 327 | 4 | 4 | 0 |
| ✅ | `camt.024.001.08` **latest** | Modify Standing Order | 339 | 4 | 4 | 0 |
| ✅ | `camt.025.001.05` | Receipt | 268 | 0 | 1 | 0 |
| ✅ | `camt.025.001.06` | Receipt | 270 | 0 | 1 | 0 |
| ✅ | `camt.025.001.07` | Receipt | 287 | 2 | 1 | 0 |
| ✅ | `camt.025.001.08` | Receipt | 368 | 3 | 1 | 0 |
| ✅ | `camt.025.001.09` **latest** | Receipt | 370 | 4 | 1 | 0 |
| ✅ | `camt.026.001.01` | Unable To Apply | 27 | 0 | 0 | 0 |
| ✅ | `camt.026.001.03` | Unable To Apply | 320 | 0 | 0 | 0 |
| ✅ | `camt.026.001.04` | Unable To Apply | 323 | 0 | 1 | 0 |
| ✅ | `camt.026.001.05` | Unable To Apply | 333 | 2 | 1 | 0 |
| ✅ | `camt.026.001.06` | Unable To Apply | 3,174 | 22 | 1 | 0 |
| ✅ | `camt.026.001.07` | Unable To Apply | 4,556 | 22 | 1 | 0 |
| ✅ | `camt.026.001.08` | Unable To Apply | 4,638 | 18 | 1 | 0 |
| ✅ | `camt.026.001.09` | Unable To Apply | 4,646 | 40 | 23 | 0 |
| ✅ | `camt.026.001.10` **latest** | Unable To Apply | 4,878 | 47 | 27 | 0 |
| ✅ | `camt.027.001.01` | Claim Non Receipt | 23 | 0 | 0 | 0 |
| ✅ | `camt.027.001.03` | Claim Non Receipt | 435 | 2 | 0 | 0 |
| ✅ | `camt.027.001.04` | Claim Non Receipt | 440 | 2 | 1 | 0 |
| ✅ | `camt.027.001.05` | Claim Non Receipt | 444 | 2 | 1 | 0 |
| ✅ | `camt.027.001.06` | Claim Non Receipt | 3,287 | 22 | 1 | 0 |
| ✅ | `camt.027.001.07` | Claim Non Receipt | 4,739 | 22 | 1 | 0 |
| ✅ | `camt.027.001.08` | Claim Non Receipt | 4,821 | 18 | 1 | 0 |
| ✅ | `camt.027.001.09` | Claim Non Receipt | 4,821 | 42 | 25 | 0 |
| ✅ | `camt.027.001.10` **latest** | Claim Non Receipt | 5,061 | 49 | 29 | 0 |
| ✅ | `camt.028.001.01` | Additional Payment Information | 592 | 0 | 0 | 0 |
| ✅ | `camt.028.001.03` | Additional Payment Information | 1,282 | 17 | 0 | 0 |
| ✅ | `camt.028.001.04` | Additional Payment Information | 1,309 | 17 | 1 | 0 |
| ✅ | `camt.028.001.05` | Additional Payment Information | 1,462 | 17 | 1 | 0 |
| ✅ | `camt.028.001.06` | Additional Payment Information | 1,501 | 17 | 1 | 0 |
| ✅ | `camt.028.001.07` | Additional Payment Information | 1,509 | 17 | 1 | 0 |
| ✅ | `camt.028.001.08` | Additional Payment Information | 4,476 | 41 | 2 | 0 |
| ✅ | `camt.028.001.09` | Additional Payment Information | 6,432 | 41 | 2 | 0 |
| ✅ | `camt.028.001.10` | Additional Payment Information | 6,514 | 37 | 2 | 0 |
| ✅ | `camt.028.001.11` | Additional Payment Information | 6,546 | 73 | 38 | 0 |
| ✅ | `camt.028.001.12` **latest** | Additional Payment Information | 6,845 | 80 | 44 | 0 |
| ✅ | `camt.029.001.01` | Resolution Of Investigation | 35 | 0 | 0 | 0 |
| ✅ | `camt.029.001.03` | Resolution Of Investigation | 3,279 | 31 | 2 | 0 |
| ✅ | `camt.029.001.04` | Resolution Of Investigation | 3,328 | 31 | 3 | 0 |
| ✅ | `camt.029.001.05` | Resolution Of Investigation | 3,678 | 31 | 3 | 0 |
| ✅ | `camt.029.001.06` | Resolution Of Investigation | 3,756 | 31 | 3 | 0 |
| ✅ | `camt.029.001.07` | Resolution Of Investigation | 3,792 | 31 | 3 | 0 |
| ✅ | `camt.029.001.08` | Resolution Of Investigation | 6,384 | 41 | 3 | 0 |
| ✅ | `camt.029.001.09` | Resolution Of Investigation | 9,297 | 41 | 3 | 0 |
| ✅ | `camt.029.001.10` | Resolution Of Investigation | 9,654 | 35 | 3 | 0 |
| ✅ | `camt.029.001.11` | Resolution Of Investigation | 9,654 | 77 | 45 | 0 |
| ✅ | `camt.029.001.12` | Resolution Of Investigation | 9,672 | 77 | 45 | 0 |
| ✅ | `camt.029.001.13` | Resolution Of Investigation | 10,162 | 83 | 51 | 0 |
| ✅ | `camt.029.001.14` **latest** | Resolution Of Investigation | 6,908 | 59 | 35 | 0 |
| ✅ | `camt.030.001.03` | Notification Of Case Assignment | 462 | 0 | 0 | 0 |
| ✅ | `camt.030.001.04` | Notification Of Case Assignment | 465 | 0 | 1 | 0 |
| ✅ | `camt.030.001.05` | Notification Of Case Assignment | 710 | 0 | 1 | 0 |
| ✅ | `camt.030.001.06` **latest** | Notification Of Case Assignment | 765 | 0 | 1 | 0 |
| ✅ | `camt.031.001.01` | Reject Case Assignment | 18 | 0 | 0 | 0 |
| ✅ | `camt.031.001.03` | Reject Investigation | 279 | 0 | 0 | 0 |
| ✅ | `camt.031.001.04` | Reject Investigation | 282 | 0 | 1 | 0 |
| ✅ | `camt.031.001.05` | Reject Investigation | 281 | 0 | 1 | 0 |
| ✅ | `camt.031.001.06` | Reject Investigation | 428 | 0 | 1 | 0 |
| ✅ | `camt.031.001.07` **latest** | Reject Investigation | 461 | 0 | 1 | 0 |
| ✅ | `camt.032.001.02` | Cancel Case Assignment | 276 | 0 | 0 | 0 |
| ✅ | `camt.032.001.03` | Cancel Case Assignment | 279 | 0 | 1 | 0 |
| ✅ | `camt.032.001.04` | Cancel Case Assignment | 426 | 0 | 1 | 0 |
| ✅ | `camt.032.001.05` **latest** | Cancel Case Assignment | 459 | 0 | 1 | 0 |
| ✅ | `camt.033.001.01` | Request For Duplicate Instruction | 15 | 0 | 0 | 0 |
| ✅ | `camt.033.001.03` | Request For Duplicate | 276 | 0 | 0 | 0 |
| ✅ | `camt.033.001.04` | Request For Duplicate | 279 | 0 | 1 | 0 |
| ✅ | `camt.033.001.05` | Request For Duplicate | 278 | 0 | 1 | 0 |
| ✅ | `camt.033.001.06` | Request For Duplicate | 425 | 0 | 1 | 0 |
| ✅ | `camt.033.001.07` **latest** | Request For Duplicate | 458 | 0 | 1 | 0 |
| ✅ | `camt.034.001.03` | Duplicate | 282 | 0 | 0 | 0 |
| ✅ | `camt.034.001.04` | Duplicate | 285 | 0 | 1 | 0 |
| ✅ | `camt.034.001.05` | Duplicate | 284 | 0 | 1 | 0 |
| ✅ | `camt.034.001.06` | Duplicate | 431 | 0 | 1 | 0 |
| ✅ | `camt.034.001.07` **latest** | Duplicate | 464 | 0 | 1 | 0 |
| ✅ | `camt.035.001.02` | Proprietary Format Investigation | 282 | 0 | 0 | 0 |
| ✅ | `camt.035.001.03` | Proprietary Format Investigation | 285 | 0 | 1 | 0 |
| ✅ | `camt.035.001.04` | Proprietary Format Investigation | 284 | 0 | 1 | 0 |
| ✅ | `camt.035.001.05` | Proprietary Format Investigation | 431 | 0 | 1 | 0 |
| ✅ | `camt.035.001.06` **latest** | Proprietary Format Investigation | 464 | 0 | 1 | 0 |
| ✅ | `camt.036.001.02` | Debit Authorisation Response | 283 | 0 | 0 | 0 |
| ✅ | `camt.036.001.03` | Debit Authorisation Response | 286 | 0 | 1 | 0 |
| ✅ | `camt.036.001.04` | Debit Authorisation Response | 285 | 0 | 1 | 0 |
| ✅ | `camt.036.001.05` | Debit Authorisation Response | 432 | 0 | 1 | 0 |
| ✅ | `camt.036.001.06` **latest** | Debit Authorisation Response | 465 | 0 | 1 | 0 |
| ✅ | `camt.037.001.03` | Debit Authorisation Request | 322 | 0 | 0 | 0 |
| ✅ | `camt.037.001.04` | Debit Authorisation Request | 325 | 0 | 1 | 0 |
| ✅ | `camt.037.001.05` | Debit Authorisation Request | 329 | 0 | 1 | 0 |
| ✅ | `camt.037.001.06` | Debit Authorisation Request | 3,170 | 20 | 1 | 0 |
| ✅ | `camt.037.001.07` | Debit Authorisation Request | 4,552 | 20 | 1 | 0 |
| ✅ | `camt.037.001.08` | Debit Authorisation Request | 4,634 | 16 | 1 | 0 |
| ✅ | `camt.037.001.09` | Debit Authorisation Request | 4,634 | 38 | 23 | 0 |
| ✅ | `camt.037.001.10` **latest** | Debit Authorisation Request | 4,866 | 45 | 27 | 0 |
| ✅ | `camt.038.001.01` | Case Status Report Request | 15 | 0 | 0 | 0 |
| ✅ | `camt.038.001.02` | Case Status Report Request | 276 | 0 | 0 | 0 |
| ✅ | `camt.038.001.03` | Case Status Report Request | 279 | 0 | 1 | 0 |
| ✅ | `camt.038.001.04` | Case Status Report Request | 426 | 0 | 1 | 0 |
| ✅ | `camt.038.001.05` **latest** | Case Status Report Request | 459 | 0 | 1 | 0 |
| ✅ | `camt.039.001.01` | Case Status Report | 30 | 0 | 0 | 0 |
| ✅ | `camt.039.001.03` | Case Status Report | 464 | 0 | 0 | 0 |
| ✅ | `camt.039.001.04` | Case Status Report | 467 | 0 | 1 | 0 |
| ✅ | `camt.039.001.05` | Case Status Report | 712 | 0 | 1 | 0 |
| ✅ | `camt.039.001.06` **latest** | Case Status Report | 767 | 0 | 1 | 0 |
| ✅ | `camt.040.001.02` | Fund Estimated Cash Forecast Report | 146 | 1 | 2 | 0 |
| ✅ | `camt.040.001.03` | Fund Estimated Cash Forecast Report | 181 | 1 | 2 | 0 |
| ✅ | `camt.040.001.04` **latest** | Fund Estimated Cash Forecast Report | 279 | 11 | 3 | 0 |
| ✅ | `camt.041.001.02` | Fund Confirmed Cash Forecast Report | 145 | 1 | 2 | 0 |
| ✅ | `camt.041.001.03` | Fund Confirmed Cash Forecast Report | 180 | 1 | 2 | 0 |
| ✅ | `camt.041.001.04` **latest** | Fund Confirmed Cash Forecast Report | 279 | 11 | 3 | 0 |
| ✅ | `camt.042.001.02` | Fund Detailed Estimated Cash Forecast Report | 246 | 7 | 2 | 0 |
| ✅ | `camt.042.001.03` | Fund Detailed Estimated Cash Forecast Report | 559 | 2 | 2 | 0 |
| ✅ | `camt.042.001.04` **latest** | Fund Detailed Estimated Cash Forecast Report | 983 | 22 | 2 | 0 |
| ✅ | `camt.043.001.02` | Fund Detailed Confirmed Cash Forecast Report | 245 | 7 | 2 | 0 |
| ✅ | `camt.043.001.03` | Fund Detailed Confirmed Cash Forecast Report | 558 | 2 | 2 | 0 |
| ✅ | `camt.043.001.04` **latest** | Fund Detailed Confirmed Cash Forecast Report | 983 | 22 | 2 | 0 |
| ✅ | `camt.044.001.01` | Fund Confirmed Cash Forecast Report Cancellation | 146 | 1 | 2 | 0 |
| ✅ | `camt.044.001.02` | Fund Confirmed Cash Forecast Report Cancellation | 180 | 1 | 2 | 0 |
| ✅ | `camt.044.001.03` **latest** | Fund Confirmed Cash Forecast Report Cancellation | 279 | 11 | 3 | 0 |
| ✅ | `camt.045.001.01` | Fund Detailed Confirmed Cash Forecast Report Cancellation | 246 | 7 | 2 | 0 |
| ✅ | `camt.045.001.02` | Fund Detailed Confirmed Cash Forecast Report Cancellation | 558 | 2 | 2 | 0 |
| ✅ | `camt.045.001.03` **latest** | Fund Detailed Confirmed Cash Forecast Report Cancellation | 983 | 22 | 2 | 0 |
| ✅ | `camt.046.001.05` | Get Reservation | 115 | 0 | 1 | 0 |
| ✅ | `camt.046.001.06` | Get Reservation | 123 | 0 | 1 | 0 |
| ✅ | `camt.046.001.07` | Get Reservation | 136 | 0 | 1 | 0 |
| ✅ | `camt.046.001.08` **latest** | Get Reservation | 142 | 1 | 1 | 0 |
| ✅ | `camt.047.001.06` | Return Reservation | 280 | 0 | 1 | 0 |
| ✅ | `camt.047.001.07` | Return Reservation | 280 | 0 | 1 | 0 |
| ✅ | `camt.047.001.08` **latest** | Return Reservation | 290 | 0 | 1 | 0 |
| ✅ | `camt.048.001.05` | Modify Reservation | 217 | 0 | 1 | 0 |
| ✅ | `camt.048.001.06` | Modify Reservation | 217 | 0 | 1 | 0 |
| ✅ | `camt.048.001.07` **latest** | Modify Reservation | 227 | 0 | 1 | 0 |
| ✅ | `camt.049.001.05` | Delete Reservation | 104 | 0 | 1 | 0 |
| ✅ | `camt.049.001.06` | Delete Reservation | 104 | 0 | 1 | 0 |
| ✅ | `camt.049.001.07` **latest** | Delete Reservation | 108 | 0 | 1 | 0 |
| ✅ | `camt.050.001.05` | Liquidity Credit Transfer | 215 | 1 | 1 | 0 |
| ✅ | `camt.050.001.06` | Liquidity Credit Transfer | 215 | 3 | 3 | 0 |
| ✅ | `camt.050.001.07` **latest** | Liquidity Credit Transfer | 223 | 3 | 3 | 0 |
| ✅ | `camt.051.001.05` | Liquidity Debit Transfer | 215 | 1 | 1 | 0 |
| ✅ | `camt.051.001.06` | Liquidity Debit Transfer | 215 | 3 | 3 | 0 |
| ✅ | `camt.051.001.07` **latest** | Liquidity Debit Transfer | 223 | 3 | 3 | 0 |
| ✅ | `camt.052.001.01` | Bank To Customer Account Report | 2,087 | 12 | 7 | 0 |
| ✅ | `camt.052.001.02` | Bank To Customer Account Report | 1,833 | 6 | 7 | 0 |
| ✅ | `camt.052.001.03` | Bank To Customer Account Report | 2,043 | 11 | 10 | 0 |
| ✅ | `camt.052.001.04` | Bank To Customer Account Report | 2,055 | 12 | 9 | 0 |
| ✅ | `camt.052.001.05` | Bank To Customer Account Report | 2,264 | 12 | 9 | 0 |
| ✅ | `camt.052.001.06` | Bank To Customer Account Report | 2,307 | 12 | 8 | 0 |
| ✅ | `camt.052.001.07` | Bank To Customer Account Report | 2,730 | 12 | 8 | 0 |
| ✅ | `camt.052.001.08` | Bank To Customer Account Report | 3,696 | 12 | 8 | 0 |
| ✅ | `camt.052.001.09` | Bank To Customer Account Report | 3,696 | 18 | 14 | 0 |
| ✅ | `camt.052.001.10` | Bank To Customer Account Report | 3,715 | 19 | 14 | 0 |
| ✅ | `camt.052.001.11` | Bank To Customer Account Report | 3,725 | 19 | 24 | 0 |
| ✅ | `camt.052.001.12` | Bank To Customer Account Report | 3,885 | 19 | 26 | 0 |
| ✅ | `camt.052.001.13` | Bank To Customer Account Report | 3,960 | 20 | 28 | 0 |
| ✅ | `camt.052.001.14` **latest** | Bank To Customer Account Report | 3,967 | 20 | 28 | 0 |
| ✅ | `camt.053.001.01` | Bank To Customer Statement | 2,088 | 12 | 7 | 0 |
| ✅ | `camt.053.001.02` | Bank To Customer Statement | 1,834 | 6 | 7 | 0 |
| ✅ | `camt.053.001.03` | Bank To Customer Statement | 2,040 | 11 | 10 | 0 |
| ✅ | `camt.053.001.04` | Bank To Customer Statement | 2,052 | 12 | 9 | 0 |
| ✅ | `camt.053.001.05` | Bank To Customer Statement | 2,265 | 12 | 9 | 0 |
| ✅ | `camt.053.001.06` | Bank To Customer Statement | 2,308 | 12 | 8 | 0 |
| ✅ | `camt.053.001.07` | Bank To Customer Statement | 2,731 | 12 | 8 | 0 |
| ✅ | `camt.053.001.08` | Bank To Customer Statement | 3,697 | 12 | 8 | 0 |
| ✅ | `camt.053.001.09` | Bank To Customer Statement | 3,697 | 18 | 14 | 0 |
| ✅ | `camt.053.001.10` | Bank To Customer Statement | 3,716 | 19 | 14 | 0 |
| ✅ | `camt.053.001.11` | Bank To Customer Statement | 3,726 | 19 | 24 | 0 |
| ✅ | `camt.053.001.12` | Bank To Customer Statement | 3,886 | 19 | 26 | 0 |
| ✅ | `camt.053.001.13` | Bank To Customer Statement | 3,961 | 20 | 28 | 0 |
| ✅ | `camt.053.001.14` **latest** | Bank To Customer Statement | 3,968 | 20 | 28 | 0 |
| ✅ | `camt.054.001.01` | Bank To Customer Debit Credit Notification | 2,012 | 11 | 7 | 0 |
| ✅ | `camt.054.001.02` | Bank To Customer Debit Credit Notification | 1,795 | 5 | 7 | 0 |
| ✅ | `camt.054.001.03` | Bank To Customer Debit Credit Notification | 2,001 | 10 | 10 | 0 |
| ✅ | `camt.054.001.04` | Bank To Customer Debit Credit Notification | 2,013 | 11 | 9 | 0 |
| ✅ | `camt.054.001.05` | Bank To Customer Debit Credit Notification | 2,226 | 11 | 9 | 0 |
| ✅ | `camt.054.001.06` | Bank To Customer Debit Credit Notification | 2,268 | 11 | 8 | 0 |
| ✅ | `camt.054.001.07` | Bank To Customer Debit Credit Notification | 2,681 | 11 | 8 | 0 |
| ✅ | `camt.054.001.08` | Bank To Customer Debit Credit Notification | 3,647 | 11 | 8 | 0 |
| ✅ | `camt.054.001.09` | Bank To Customer Debit Credit Notification | 3,647 | 17 | 14 | 0 |
| ✅ | `camt.054.001.10` | Bank To Customer Debit Credit Notification | 3,666 | 18 | 14 | 0 |
| ✅ | `camt.054.001.11` | Bank To Customer Debit Credit Notification | 3,676 | 18 | 24 | 0 |
| ✅ | `camt.054.001.12` | Bank To Customer Debit Credit Notification | 3,836 | 18 | 26 | 0 |
| ✅ | `camt.054.001.13` | Bank To Customer Debit Credit Notification | 3,911 | 19 | 28 | 0 |
| ✅ | `camt.054.001.14` **latest** | Bank To Customer Debit Credit Notification | 3,918 | 19 | 28 | 0 |
| ✅ | `camt.055.001.01` | Customer Payment Cancellation Request | 1,740 | 22 | 0 | 0 |
| ✅ | `camt.055.001.02` | Customer Payment Cancellation Request | 1,766 | 22 | 1 | 0 |
| ✅ | `camt.055.001.03` | Customer Payment Cancellation Request | 1,770 | 23 | 2 | 0 |
| ✅ | `camt.055.001.04` | Customer Payment Cancellation Request | 1,945 | 23 | 2 | 0 |
| ✅ | `camt.055.001.05` | Customer Payment Cancellation Request | 1,984 | 23 | 2 | 0 |
| ✅ | `camt.055.001.06` | Customer Payment Cancellation Request | 2,002 | 23 | 2 | 0 |
| ✅ | `camt.055.001.07` | Customer Payment Cancellation Request | 2,179 | 23 | 2 | 0 |
| ✅ | `camt.055.001.08` | Customer Payment Cancellation Request | 3,153 | 23 | 2 | 0 |
| ✅ | `camt.055.001.09` | Customer Payment Cancellation Request | 3,194 | 21 | 2 | 0 |
| ✅ | `camt.055.001.10` | Customer Payment Cancellation Request | 3,194 | 32 | 13 | 0 |
| ✅ | `camt.055.001.11` | Customer Payment Cancellation Request | 3,194 | 32 | 13 | 0 |
| ✅ | `camt.055.001.12` | Customer Payment Cancellation Request | 3,367 | 34 | 15 | 0 |
| ✅ | `camt.055.001.13` **latest** | Customer Payment Cancellation Request | 3,371 | 34 | 15 | 0 |
| ✅ | `camt.056.001.01` | FI To FI Payment Cancellation Request | 1,671 | 17 | 0 | 0 |
| ✅ | `camt.056.001.02` | FI To FI Payment Cancellation Request | 1,697 | 17 | 1 | 0 |
| ✅ | `camt.056.001.03` | FI To FI Payment Cancellation Request | 1,701 | 18 | 2 | 0 |
| ✅ | `camt.056.001.04` | FI To FI Payment Cancellation Request | 1,876 | 18 | 2 | 0 |
| ✅ | `camt.056.001.05` | FI To FI Payment Cancellation Request | 1,915 | 18 | 2 | 0 |
| ✅ | `camt.056.001.06` | FI To FI Payment Cancellation Request | 1,929 | 18 | 2 | 0 |
| ✅ | `camt.056.001.07` | FI To FI Payment Cancellation Request | 2,106 | 18 | 2 | 0 |
| ✅ | `camt.056.001.08` | FI To FI Payment Cancellation Request | 3,066 | 18 | 2 | 0 |
| ✅ | `camt.056.001.09` | FI To FI Payment Cancellation Request | 3,107 | 16 | 2 | 0 |
| ✅ | `camt.056.001.10` | FI To FI Payment Cancellation Request | 3,107 | 27 | 13 | 0 |
| ✅ | `camt.056.001.11` | FI To FI Payment Cancellation Request | 3,272 | 29 | 15 | 0 |
| ✅ | `camt.056.001.12` **latest** | FI To FI Payment Cancellation Request | 3,276 | 29 | 15 | 0 |
| ✅ | `camt.057.001.02` | Notification To Receive | 945 | 14 | 0 | 0 |
| ✅ | `camt.057.001.03` | Notification To Receive | 964 | 14 | 1 | 0 |
| ✅ | `camt.057.001.04` | Notification To Receive | 1,118 | 14 | 1 | 0 |
| ✅ | `camt.057.001.05` | Notification To Receive | 1,157 | 14 | 1 | 0 |
| ✅ | `camt.057.001.06` | Notification To Receive | 1,696 | 14 | 1 | 0 |
| ✅ | `camt.057.001.07` | Notification To Receive | 1,696 | 18 | 5 | 0 |
| ✅ | `camt.057.001.08` | Notification To Receive | 1,839 | 19 | 9 | 0 |
| ✅ | `camt.057.001.09` **latest** | Notification To Receive | 1,845 | 19 | 9 | 0 |
| ✅ | `camt.058.001.02` | Notification To Receive Cancellation Advice | 948 | 13 | 0 | 0 |
| ✅ | `camt.058.001.03` | Notification To Receive Cancellation Advice | 967 | 13 | 1 | 0 |
| ✅ | `camt.058.001.04` | Notification To Receive Cancellation Advice | 1,121 | 13 | 1 | 0 |
| ✅ | `camt.058.001.05` | Notification To Receive Cancellation Advice | 1,160 | 13 | 1 | 0 |
| ✅ | `camt.058.001.06` | Notification To Receive Cancellation Advice | 1,699 | 13 | 1 | 0 |
| ✅ | `camt.058.001.07` | Notification To Receive Cancellation Advice | 1,699 | 17 | 5 | 0 |
| ✅ | `camt.058.001.08` | Notification To Receive Cancellation Advice | 1,771 | 17 | 5 | 0 |
| ✅ | `camt.058.001.09` | Notification To Receive Cancellation Advice | 1,858 | 17 | 7 | 0 |
| ✅ | `camt.058.001.10` **latest** | Notification To Receive Cancellation Advice | 1,862 | 17 | 7 | 0 |
| ✅ | `camt.059.001.02` | Notification To Receive Status Report | 951 | 12 | 1 | 0 |
| ✅ | `camt.059.001.03` | Notification To Receive Status Report | 970 | 12 | 2 | 0 |
| ✅ | `camt.059.001.04` | Notification To Receive Status Report | 1,124 | 12 | 2 | 0 |
| ✅ | `camt.059.001.05` | Notification To Receive Status Report | 1,163 | 12 | 2 | 0 |
| ✅ | `camt.059.001.06` | Notification To Receive Status Report | 1,702 | 12 | 2 | 0 |
| ✅ | `camt.059.001.07` | Notification To Receive Status Report | 1,702 | 16 | 6 | 0 |
| ✅ | `camt.059.001.08` | Notification To Receive Status Report | 1,784 | 16 | 8 | 0 |
| ✅ | `camt.059.001.09` **latest** | Notification To Receive Status Report | 1,788 | 16 | 8 | 0 |
| ✅ | `camt.060.001.02` | Account Reporting Request | 276 | 0 | 0 | 0 |
| ✅ | `camt.060.001.03` | Account Reporting Request | 280 | 0 | 1 | 0 |
| ✅ | `camt.060.001.04` | Account Reporting Request | 296 | 0 | 1 | 0 |
| ✅ | `camt.060.001.05` | Account Reporting Request | 429 | 0 | 1 | 0 |
| ✅ | `camt.060.001.06` | Account Reporting Request | 429 | 1 | 2 | 0 |
| ✅ | `camt.060.001.07` **latest** | Account Reporting Request | 455 | 1 | 2 | 0 |
| ✅ | `camt.061.001.01` | Pay In Call | 35 | 0 | 0 | 0 |
| ✅ | `camt.061.001.02` **latest** | Pay In Call | 53 | 0 | 1 | 0 |
| ✅ | `camt.062.001.02` | Pay In Schedule | 54 | 0 | 0 | 0 |
| ✅ | `camt.062.001.03` **latest** | Pay In Schedule | 72 | 0 | 1 | 0 |
| ✅ | `camt.063.001.01` | Pay In Schedule Confirmation | 6 | 0 | 0 | 0 |
| ✅ | `camt.063.001.02` **latest** | Pay In Event Acknowledgement | 12 | 0 | 1 | 0 |
| ✅ | `camt.064.001.01` **latest** | Limit Utilisation Journal Query | 90 | 0 | 1 | 0 |
| ✅ | `camt.065.001.01` **latest** | Limit Utilisation Journal Report | 177 | 0 | 1 | 0 |
| ✅ | `camt.066.001.01` | Intra Balance Movement Instruction | 336 | 2 | 1 | 0 |
| ✅ | `camt.066.001.02` **latest** | Intra Balance Movement Instruction | 339 | 3 | 2 | 0 |
| ✅ | `camt.067.001.01` | Intra Balance Movement Status Advice | 399 | 4 | 2 | 0 |
| ✅ | `camt.067.001.02` **latest** | Intra Balance Movement Status Advice | 403 | 5 | 3 | 0 |
| ✅ | `camt.068.001.01` | Intra Balance Movement Confirmation | 295 | 0 | 1 | 0 |
| ✅ | `camt.068.001.02` **latest** | Intra Balance Movement Confirmation | 299 | 1 | 2 | 0 |
| ✅ | `camt.069.001.03` | Get Standing Order | 236 | 0 | 1 | 0 |
| ✅ | `camt.069.001.04` | Get Standing Order | 236 | 1 | 2 | 0 |
| ✅ | `camt.069.001.05` **latest** | Get Standing Order | 246 | 2 | 2 | 0 |
| ✅ | `camt.070.001.04` | Return Standing Order | 535 | 0 | 1 | 0 |
| ✅ | `camt.070.001.05` | Return Standing Order | 535 | 3 | 4 | 0 |
| ✅ | `camt.070.001.06` **latest** | Return Standing Order | 559 | 3 | 4 | 0 |
| ✅ | `camt.071.001.03` | Delete Standing Order | 204 | 0 | 1 | 0 |
| ✅ | `camt.071.001.04` | Delete Standing Order | 204 | 2 | 3 | 0 |
| ✅ | `camt.071.001.05` **latest** | Delete Standing Order | 214 | 2 | 3 | 0 |
| ✅ | `camt.072.001.01` | Intra Balance Movement Modification Request | 357 | 4 | 1 | 0 |
| ✅ | `camt.072.001.02` **latest** | Intra Balance Movement Modification Request | 361 | 5 | 2 | 0 |
| ✅ | `camt.073.001.01` | Intra Balance Movement Modification Request Status Advice | 450 | 5 | 1 | 0 |
| ✅ | `camt.073.001.02` **latest** | Intra Balance Movement Modification Request Status Advice | 453 | 6 | 2 | 0 |
| ✅ | `camt.074.001.01` | Intra Balance Movement Cancellation Request | 289 | 2 | 1 | 0 |
| ✅ | `camt.074.001.02` **latest** | Intra Balance Movement Cancellation Request | 293 | 3 | 2 | 0 |
| ✅ | `camt.075.001.01` | Intra Balance Movement Cancellation Request Status Advice | 391 | 3 | 1 | 0 |
| ✅ | `camt.075.001.02` **latest** | Intra Balance Movement Cancellation Request Status Advice | 394 | 4 | 2 | 0 |
| ✅ | `camt.076.001.01` **latest** | Billing Report Request | 99 | 0 | 1 | 0 |
| ✅ | `camt.077.001.01` **latest** | Billing Report | 856 | 0 | 1 | 0 |
| ✅ | `camt.078.001.01` | Intra Balance Movement Query | 504 | 2 | 1 | 0 |
| ✅ | `camt.078.001.02` **latest** | Intra Balance Movement Query | 508 | 2 | 1 | 0 |
| ✅ | `camt.079.001.01` | Intra Balance Movement Query Response | 802 | 10 | 3 | 0 |
| ✅ | `camt.079.001.02` **latest** | Intra Balance Movement Query Response | 815 | 14 | 7 | 0 |
| ✅ | `camt.080.001.01` | Intra Balance Movement Modification Query | 274 | 0 | 1 | 0 |
| ✅ | `camt.080.001.02` **latest** | Intra Balance Movement Modification Query | 278 | 0 | 1 | 0 |
| ✅ | `camt.081.001.01` | Intra Balance Movement Modification Report | 739 | 11 | 1 | 0 |
| ✅ | `camt.081.001.02` **latest** | Intra Balance Movement Modification Report | 750 | 13 | 7 | 0 |
| ✅ | `camt.082.001.01` | Intra Balance Movement Cancellation Query | 274 | 0 | 1 | 0 |
| ✅ | `camt.082.001.02` **latest** | Intra Balance Movement Cancellation Query | 278 | 0 | 1 | 0 |
| ✅ | `camt.083.001.01` | Intra Balance Movement Cancellation Report | 687 | 9 | 1 | 0 |
| ✅ | `camt.083.001.02` **latest** | Intra Balance Movement Cancellation Report | 700 | 13 | 5 | 0 |
| ✅ | `camt.084.001.01` | Intra Balance Movement Posting Report | 442 | 3 | 2 | 0 |
| ✅ | `camt.084.001.02` **latest** | Intra Balance Movement Posting Report | 446 | 4 | 3 | 0 |
| ✅ | `camt.085.001.01` | Intra Balance Movement Pending Report | 623 | 8 | 2 | 0 |
| ✅ | `camt.085.001.02` **latest** | Intra Balance Movement Pending Report | 627 | 9 | 3 | 0 |
| ✅ | `camt.086.001.01` | Bank Services Billing Statement | 701 | 1 | 1 | 0 |
| ✅ | `camt.086.001.02` | Bank Services Billing Statement | 714 | 2 | 2 | 0 |
| ✅ | `camt.086.001.03` | Bank Services Billing Statement | 830 | 2 | 2 | 0 |
| ✅ | `camt.086.001.04` | Bank Services Billing Statement | 830 | 4 | 4 | 0 |
| ✅ | `camt.086.001.05` **latest** | Bank Services Billing Statement | 852 | 4 | 4 | 0 |
| ✅ | `camt.087.001.01` | Request To Modify Payment | 879 | 2 | 1 | 0 |
| ✅ | `camt.087.001.02` | Request To Modify Payment | 1,032 | 2 | 1 | 0 |
| ✅ | `camt.087.001.03` | Request To Modify Payment | 1,071 | 2 | 1 | 0 |
| ✅ | `camt.087.001.04` | Request To Modify Payment | 1,079 | 2 | 1 | 0 |
| ✅ | `camt.087.001.05` | Request To Modify Payment | 3,922 | 22 | 1 | 0 |
| ✅ | `camt.087.001.06` | Request To Modify Payment | 5,572 | 22 | 1 | 0 |
| ✅ | `camt.087.001.07` | Request To Modify Payment | 5,654 | 18 | 1 | 0 |
| ✅ | `camt.087.001.08` | Request To Modify Payment | 5,686 | 46 | 29 | 0 |
| ✅ | `camt.087.001.09` **latest** | Request To Modify Payment | 5,949 | 53 | 35 | 0 |
| ✅ | `camt.088.001.01` | Net Report | 342 | 1 | 3 | 0 |
| ✅ | `camt.088.001.02` | Net Report | 342 | 1 | 3 | 0 |
| ✅ | `camt.088.001.03` | Net Report | 343 | 1 | 3 | 0 |
| ✅ | `camt.088.001.04` **latest** | Net Report | 355 | 2 | 3 | 0 |
| ✅ | `camt.101.001.01` | Create Limit | 191 | 2 | 1 | 0 |
| ✅ | `camt.101.001.02` **latest** | Create Limit | 199 | 2 | 1 | 0 |
| ✅ | `camt.102.001.01` | Create Standing Order | 326 | 0 | 1 | 0 |
| ✅ | `camt.102.001.02` | Create Standing Order | 327 | 4 | 4 | 0 |
| ✅ | `camt.102.001.03` **latest** | Create Standing Order | 339 | 4 | 4 | 0 |
| ✅ | `camt.103.001.01` | Create Reservation | 119 | 0 | 1 | 0 |
| ✅ | `camt.103.001.02` | Create Reservation | 119 | 0 | 1 | 0 |
| ✅ | `camt.103.001.03` **latest** | Create Reservation | 123 | 0 | 1 | 0 |
| ✅ | `camt.104.001.01` **latest** | Create Member | 95 | 0 | 1 | 0 |
| ✅ | `camt.105.001.01` | Charges Payment Notification | 246 | 2 | 3 | 0 |
| ✅ | `camt.105.001.02` | Charges Payment Notification | 1,369 | 19 | 10 | 0 |
| ✅ | `camt.105.001.03` **latest** | Charges Payment Notification | 1,660 | 22 | 13 | 0 |
| ✅ | `camt.106.001.01` | Charges Payment Request | 245 | 2 | 3 | 0 |
| ✅ | `camt.106.001.02` | Charges Payment Request | 1,369 | 19 | 10 | 0 |
| ✅ | `camt.106.001.03` **latest** | Charges Payment Request | 2,469 | 31 | 21 | 0 |
| ✅ | `camt.107.001.01` | Cheque Presentment Notification | 309 | 3 | 4 | 0 |
| ✅ | `camt.107.001.02` **latest** | Cheque Presentment Notification | 323 | 3 | 4 | 0 |
| ✅ | `camt.108.001.01` | Cheque Cancellation Or Stop Request | 223 | 2 | 3 | 0 |
| ✅ | `camt.108.001.02` **latest** | Cheque Cancellation Or Stop Request | 232 | 2 | 3 | 0 |
| ✅ | `camt.109.001.01` | Cheque Cancellation Or Stop Report | 224 | 2 | 3 | 0 |
| ✅ | `camt.109.001.02` **latest** | Cheque Cancellation Or Stop Report | 233 | 2 | 3 | 0 |
| ✅ | `camt.110.001.01` | Investigation Request | 5,189 | 49 | 29 | 0 |
| ✅ | `camt.110.001.02` **latest** | Investigation Request | 5,197 | 53 | 29 | 0 |
| ✅ | `camt.111.001.01` | Investigation Response | 6,417 | 51 | 32 | 0 |
| ✅ | `camt.111.001.02` | Investigation Response | 6,416 | 51 | 32 | 0 |
| ✅ | `camt.111.001.03` **latest** | Investigation Response | 6,425 | 55 | 32 | 0 |
| ✅ | `camt.113.001.01` **latest** | Cash Deposit Request | 567 | 1 | 2 | 0 |
| ✅ | `camt.114.001.01` **latest** | Cash Withdrawal Request | 592 | 1 | 2 | 0 |
| ✅ | `camt.115.001.01` **latest** | Cash Deposit Or Withdrawal Status Update | 191 | 2 | 1 | 0 |
| ✅ | `camt.116.001.01` **latest** | Cash Deposit Or Withdrawal Cancellation Request | 100 | 0 | 1 | 0 |

[All areas](../MessageCoverage.md)
